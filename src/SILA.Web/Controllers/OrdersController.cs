using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Models.ViewModels.Orders;
using SILA.Web.Services.Interfaces;
using SILA.Web.Services.Localization;

namespace SILA.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly IMaterialOrderService _orderService;
    private readonly IOwnershipService _ownershipService;
    private readonly IStatusHistoryService _statusHistoryService;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAppLocalizer _L;

    public OrdersController(
        IMaterialOrderService orderService,
        IOwnershipService ownershipService,
        IStatusHistoryService statusHistoryService,
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IAppLocalizer? localizer = null)
    {
        _orderService = orderService;
        _ownershipService = ownershipService;
        _statusHistoryService = statusHistoryService;
        _context = context;
        _userManager = userManager;
        _L = localizer ?? NullAppLocalizer.Instance;
    }

    /// <summary>
    /// Displays a list of orders for the authenticated user's organization.
    /// Suppliers view incoming customer orders; Brands and Factories view their placed purchases.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(MaterialOrderStatus? status = null)
    {
        var userId = GetUserId();
        var userOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);

        if (!userOrgId.HasValue)
        {
            TempData["ErrorMessage"] = _L["Msg_NeedOrgProfile"];
            return RedirectToAction("Index", "Home");
        }

        bool isSupplier = User.IsInRole("Supplier");
        var allOrders = isSupplier
            ? await _orderService.GetOrdersBySupplierAsync(userOrgId.Value)
            : await _orderService.GetOrdersByBuyerAsync(userOrgId.Value);

        var orderList = allOrders.ToList();

        var viewModel = new OrderIndexViewModel
        {
            IsSupplier = isSupplier,
            CurrentStatus = status,
            TotalCount = orderList.Count,
            PendingCount = orderList.Count(o => o.Status == MaterialOrderStatus.PendingReview),
            ConfirmedCount = orderList.Count(o => o.Status == MaterialOrderStatus.Confirmed),
            DispatchedCount = orderList.Count(o => o.Status == MaterialOrderStatus.Dispatched),
            DeliveredCount = orderList.Count(o => o.Status == MaterialOrderStatus.Delivered),
            RejectedCount = orderList.Count(o => o.Status == MaterialOrderStatus.Rejected),
            CancelledCount = orderList.Count(o => o.Status == MaterialOrderStatus.Cancelled),
            Orders = status.HasValue ? orderList.Where(o => o.Status == status.Value).ToList() : orderList
        };

        return View(viewModel);
    }

    /// <summary>
    /// Displays checkout review page for purchasing raw materials.
    /// Accessible only to Buyer roles (Brand Owner or Factory Owner).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Brand,Factory")]
    public async Task<IActionResult> Checkout(int listingId, int quantity = 1)
    {
        if (listingId <= 0)
        {
            return BadRequest();
        }

        var userId = GetUserId();
        var buyerOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);
        if (!buyerOrgId.HasValue)
        {
            TempData["ErrorMessage"] = _L["Msg_NeedOrgProfile"];
            return RedirectToAction("Index", "Home");
        }

        var listing = await _context.MaterialListings
            .AsNoTracking()
            .Include(l => l.SupplierOrganization)
            .FirstOrDefaultAsync(l => l.Id == listingId);

        if (listing == null)
        {
            return NotFound();
        }

        if (listing.SupplierOrganizationId == buyerOrgId.Value)
        {
            TempData["ErrorMessage"] = _L["Msg_SelfOrderBlocked"];
            return RedirectToAction("Details", "Materials", new { id = listingId });
        }

        if (!listing.IsActive)
        {
            TempData["ErrorMessage"] = _L["Msg_ListingDeactivatedOrder"];
            return RedirectToAction("Browse", "Materials");
        }

        if (listing.AvailableQuantity <= 0)
        {
            TempData["ErrorMessage"] = _L["Msg_OutOfStockOrder"];
            return RedirectToAction("Details", "Materials", new { id = listingId });
        }

        var initialQuantity = quantity > 0 && quantity <= listing.AvailableQuantity ? quantity : 1;

        var viewModel = new OrderCheckoutViewModel
        {
            ListingId = listing.Id,
            ListingName = listing.Name,
            Category = listing.Category,
            Unit = listing.Unit,
            UnitPrice = listing.UnitPrice,
            AvailableQuantity = listing.AvailableQuantity,
            Quantity = initialQuantity,
            SupplierOrgId = listing.SupplierOrganizationId,
            SupplierName = listing.SupplierOrganization.Name,
            SupplierCity = listing.SupplierOrganization.City,
            SupplierPhone = listing.SupplierOrganization.ContactPhone
        };

        return View(viewModel);
    }

    /// <summary>
    /// Submits a new material order from checkout.
    /// Captures price and name snapshots, assigns PendingReview status, and alerts the supplier.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Brand,Factory")]
    public async Task<IActionResult> SubmitCheckout(OrderCheckoutSubmitModel model)
    {
        var userId = GetUserId();
        var buyerOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);
        if (!buyerOrgId.HasValue)
        {
            TempData["ErrorMessage"] = _L["Msg_NeedOrgProfile"];
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            return await ReloadCheckoutView(model.ListingId, model.Quantity);
        }

        try
        {
            var order = await _orderService.CreateOrderAsync(
                buyerOrgId.Value,
                model.SupplierOrgId,
                new[] { (model.ListingId, model.Quantity) });

            TempData["SuccessMessage"] = _L["Msg_OrderSubmitted", order.Id];
            return RedirectToAction(nameof(Details), new { id = order.Id });
        }
        catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await ReloadCheckoutView(model.ListingId, model.Quantity);
        }
    }

    /// <summary>
    /// Displays complete details of an order including line snapshots, financial totals,
    /// status badges, and chronological audit history.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var userId = GetUserId();

        // Record-level authorization - user's organization must be Buyer or Supplier
        var hasAccess = await _ownershipService.CanAccessMaterialOrderAsync(userId, id);
        if (!hasAccess)
        {
            return Forbid();
        }

        var order = await _orderService.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        var userOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);
        var history = await _statusHistoryService.GetHistoryAsync(StatusRecordType.Order, id);

        var viewModel = new OrderDetailsViewModel
        {
            Order = order,
            History = history,
            IsBuyer = userOrgId.HasValue && userOrgId.Value == order.BuyerOrganizationId,
            IsSupplier = userOrgId.HasValue && userOrgId.Value == order.SupplierOrganizationId,
            RejectForm = new OrderRejectViewModel { OrderId = id }
        };

        return View(viewModel);
    }

    /// <summary>
    /// Confirms a pending order and atomically deducts inventory using RowVersion concurrency.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Supplier")]
    public async Task<IActionResult> Confirm(int id)
    {
        var userId = GetUserId();
        var hasAccess = await _ownershipService.CanAccessMaterialOrderAsync(userId, id);
        if (!hasAccess)
        {
            return Forbid();
        }

        var userOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);
        if (!userOrgId.HasValue)
        {
            return Forbid();
        }

        var success = await _orderService.ConfirmOrderAsync(id, userOrgId.Value, userId);
        if (success)
        {
            TempData["SuccessMessage"] = _L["Msg_OrderConfirmed", id];
        }
        else
        {
            TempData["ErrorMessage"] = _L["Msg_OrderConfirmFail"];
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Rejects a pending order with a mandatory explanation note.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Supplier")]
    public async Task<IActionResult> Reject(OrderRejectViewModel model)
    {
        var userId = GetUserId();
        var hasAccess = await _ownershipService.CanAccessMaterialOrderAsync(userId, model.OrderId);
        if (!hasAccess)
        {
            return Forbid();
        }

        var userOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);
        if (!userOrgId.HasValue)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(model.Reason))
        {
            TempData["ErrorMessage"] = _L["Msg_RejectReasonReq"];
            return RedirectToAction(nameof(Details), new { id = model.OrderId });
        }

        var success = await _orderService.RejectOrderAsync(model.OrderId, userOrgId.Value, userId, model.Reason);
        if (success)
        {
            TempData["SuccessMessage"] = _L["Msg_OrderRejected", model.OrderId];
        }
        else
        {
            TempData["ErrorMessage"] = _L["Msg_OrderRejectFail"];
        }

        return RedirectToAction(nameof(Details), new { id = model.OrderId });
    }

    /// <summary>
    /// Progresses a confirmed order to Dispatched status.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Supplier")]
    public async Task<IActionResult> Dispatch(int id)
    {
        var userId = GetUserId();
        var hasAccess = await _ownershipService.CanAccessMaterialOrderAsync(userId, id);
        if (!hasAccess)
        {
            return Forbid();
        }

        var userOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);
        if (!userOrgId.HasValue)
        {
            return Forbid();
        }

        var success = await _orderService.DispatchOrderAsync(id, userOrgId.Value, userId);
        if (success)
        {
            TempData["SuccessMessage"] = _L["Msg_OrderDispatched", id];
        }
        else
        {
            TempData["ErrorMessage"] = _L["Msg_OrderDispatchFail"];
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Progresses a dispatched order to Delivered status.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Supplier")]
    public async Task<IActionResult> Deliver(int id)
    {
        var userId = GetUserId();
        var hasAccess = await _ownershipService.CanAccessMaterialOrderAsync(userId, id);
        if (!hasAccess)
        {
            return Forbid();
        }

        var userOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);
        if (!userOrgId.HasValue)
        {
            return Forbid();
        }

        var success = await _orderService.DeliverOrderAsync(id, userOrgId.Value, userId);
        if (success)
        {
            TempData["SuccessMessage"] = _L["Msg_OrderDelivered", id];
        }
        else
        {
            TempData["ErrorMessage"] = _L["Msg_OrderDeliverFail"];
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Allows the buyer to cancel an order while it is pending review.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Brand,Factory")]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = GetUserId();
        var hasAccess = await _ownershipService.CanAccessMaterialOrderAsync(userId, id);
        if (!hasAccess)
        {
            return Forbid();
        }

        var userOrgId = await _ownershipService.GetUserOrganizationIdAsync(userId);
        if (!userOrgId.HasValue)
        {
            return Forbid();
        }

        var success = await _orderService.CancelOrderAsync(id, userOrgId.Value, userId);
        if (success)
        {
            TempData["SuccessMessage"] = _L["Msg_OrderCancelled", id];
        }
        else
        {
            TempData["ErrorMessage"] = _L["Msg_OrderCancelFail"];
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    private async Task<IActionResult> ReloadCheckoutView(int listingId, int quantity)
    {
        var listing = await _context.MaterialListings
            .AsNoTracking()
            .Include(l => l.SupplierOrganization)
            .FirstOrDefaultAsync(l => l.Id == listingId);

        if (listing == null)
        {
            return NotFound();
        }

        var viewModel = new OrderCheckoutViewModel
        {
            ListingId = listing.Id,
            ListingName = listing.Name,
            Category = listing.Category,
            Unit = listing.Unit,
            UnitPrice = listing.UnitPrice,
            AvailableQuantity = listing.AvailableQuantity,
            Quantity = quantity > 0 ? quantity : 1,
            SupplierOrgId = listing.SupplierOrganizationId,
            SupplierName = listing.SupplierOrganization.Name,
            SupplierCity = listing.SupplierOrganization.City,
            SupplierPhone = listing.SupplierOrganization.ContactPhone
        };

        return View("Checkout", viewModel);
    }
}
