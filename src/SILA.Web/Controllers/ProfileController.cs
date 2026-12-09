using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Models.ViewModels.Profile;
using SILA.Web.Services.Interfaces;
using SILA.Web.Services.Localization;

namespace SILA.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IOrganizationService _organizationService;
    private readonly IVerificationService _verificationService;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<ProfileController> _logger;
    private readonly IAppLocalizer _L;

    private static readonly string[] AllowedDocumentExtensions = [".pdf", ".png", ".jpg", ".jpeg"];
    private static readonly string[] AllowedLogoExtensions = [".png", ".jpg", ".jpeg", ".svg"];
    private const long MaxDocumentSize = 5 * 1024 * 1024;
    private const long MaxLogoSize = 2 * 1024 * 1024;

    public ProfileController(
        UserManager<ApplicationUser> userManager,
        IOrganizationService organizationService,
        IVerificationService verificationService,
        IWebHostEnvironment env,
        ILogger<ProfileController> logger,
        IAppLocalizer? localizer = null)
    {
        _userManager = userManager;
        _organizationService = organizationService;
        _verificationService = verificationService;
        _env = env;
        _logger = logger;
        _L = localizer ?? NullAppLocalizer.Instance;
    }

    // ─────────────────────────────────────────────────────────────
    // 1. VIEW PROFILE & DOCUMENTS
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var org = await _organizationService.GetByUserIdAsync(user.Id);
        if (org == null)
        {
            // Admin users do not have an Organization profile
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }

            return NotFound("Organization profile not found.");
        }

        var documents = await _verificationService.GetDocumentsByOrganizationIdAsync(org.Id);

        var viewModel = new ProfileViewModel
        {
            OrganizationId = org.Id,
            OwnerEmail = user.Email ?? string.Empty,
            OwnerFullName = user.FullName,
            Role = org.Type,
            Name = org.Name,
            Description = org.Description,
            City = org.City,
            ContactPhone = org.ContactPhone,
            LogoPath = org.LogoPath,
            InstagramUrl = org.InstagramUrl,
            PortfolioText = org.PortfolioText,
            Address = org.Address,
            VerificationStatus = org.VerificationStatus,
            VerificationNote = org.VerificationNote,
            CreatedAt = org.CreatedAt,
            UpdatedAt = org.UpdatedAt,
            Documents = documents,
            UploadModel = new UploadVerificationDocumentViewModel { OrganizationId = org.Id }
        };

        return View(viewModel);
    }

    // ─────────────────────────────────────────────────────────────
    // 2. EDIT PROFILE
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var org = await _organizationService.GetByUserIdAsync(user.Id);
        if (org == null)
        {
            return NotFound("Organization not found.");
        }

        var model = new EditProfileViewModel
        {
            OrganizationId = org.Id,
            Role = org.Type,
            Name = org.Name,
            City = org.City,
            ContactPhone = org.ContactPhone,
            Description = org.Description,
            InstagramUrl = org.InstagramUrl,
            PortfolioText = org.PortfolioText,
            Address = org.Address
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Record-level authorization - user can only edit their own organization
        var userOrg = await _organizationService.GetByUserIdAsync(user.Id);
        if (userOrg == null || userOrg.Id != model.OrganizationId)
        {
            _logger.LogWarning("Security violation: User {UserId} attempted to modify Organization {OrgId}", user.Id, model.OrganizationId);
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            model.Role = userOrg.Type;
            return View(model);
        }

        // Handle optional logo upload
        string? logoRelativePath = null;
        if (model.LogoFile != null && model.LogoFile.Length > 0)
        {
            var ext = Path.GetExtension(model.LogoFile.FileName).ToLowerInvariant();
            if (!AllowedLogoExtensions.Contains(ext))
            {
                ModelState.AddModelError(nameof(model.LogoFile), _L["Msg_InvalidLogoFormat"]);
                model.Role = userOrg.Type;
                return View(model);
            }

            if (model.LogoFile.Length > MaxLogoSize)
            {
                ModelState.AddModelError(nameof(model.LogoFile), _L["Msg_LogoTooBig"]);
                model.Role = userOrg.Type;
                return View(model);
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "logos");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(model.LogoFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.LogoFile.CopyToAsync(stream);
            }

            logoRelativePath = $"/uploads/logos/{uniqueFileName}";
        }

        userOrg.Name = model.Name;
        userOrg.City = model.City;
        userOrg.ContactPhone = model.ContactPhone;
        userOrg.Description = model.Description;
        userOrg.InstagramUrl = model.InstagramUrl;
        userOrg.PortfolioText = model.PortfolioText;
        userOrg.Address = model.Address;

        if (logoRelativePath != null)
        {
            userOrg.LogoPath = logoRelativePath;
        }

        var updated = await _organizationService.UpdateProfileAsync(userOrg);
        if (!updated)
        {
            ModelState.AddModelError(string.Empty, _L["Msg_ProfileUpdateFail"]);
            model.Role = userOrg.Type;
            return View(model);
        }

        TempData["SuccessMessage"] = _L["Msg_ProfileUpdated"];
        return RedirectToAction(nameof(Index));
    }

    // ─────────────────────────────────────────────────────────────
    // 3. UPLOAD VERIFICATION DOCUMENT
    // ─────────────────────────────────────────────────────────────

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDocument(UploadVerificationDocumentViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Record-level authorization - user can only upload documents for their own organization
        var userOrg = await _organizationService.GetByUserIdAsync(user.Id);
        if (userOrg == null || userOrg.Id != model.OrganizationId)
        {
            _logger.LogWarning("Security violation: User {UserId} attempted to upload document for Organization {OrgId}", user.Id, model.OrganizationId);
            return Forbid();
        }

        if (model.File == null || model.File.Length == 0)
        {
            TempData["ErrorMessage"] = _L["Msg_SelectDocFile"];
            return RedirectToAction(nameof(Index));
        }

        var ext = Path.GetExtension(model.File.FileName).ToLowerInvariant();
        if (!AllowedDocumentExtensions.Contains(ext))
        {
            TempData["ErrorMessage"] = _L["Msg_UnsupportedDocType"];
            return RedirectToAction(nameof(Index));
        }

        if (model.File.Length > MaxDocumentSize)
        {
            TempData["ErrorMessage"] = _L["Msg_DocTooBig"];
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "verification");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(model.File.FileName)}";
            var physicalPath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }

            var relativePath = $"/uploads/verification/{uniqueFileName}";
            var docType = string.IsNullOrWhiteSpace(model.DocumentType) ? "Verification Proof" : model.DocumentType.Trim();

            await _verificationService.SubmitVerificationDocumentAsync(userOrg.Id, docType, relativePath);

            TempData["SuccessMessage"] = _L["Msg_DocUploaded"];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload verification document for Org {OrgId}", userOrg.Id);
            TempData["ErrorMessage"] = _L["Msg_DocUploadFail"];
        }

        return RedirectToAction(nameof(Index));
    }
}

