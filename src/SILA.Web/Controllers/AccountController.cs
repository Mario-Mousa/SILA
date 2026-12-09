using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Models.ViewModels.Account;
using SILA.Web.Services.Interfaces;
using SILA.Web.Services.Localization;

namespace SILA.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ApplicationDbContext _context;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<AccountController> _logger;
    private readonly IAppLocalizer _L;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ApplicationDbContext context,
        IEmailSender emailSender,
        ILogger<AccountController> logger,
        IAppLocalizer? localizer = null)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _emailSender = emailSender;
        _logger = logger;
        _L = localizer ?? NullAppLocalizer.Instance;
    }

    // ─────────────────────────────────────────────────────────────
    // 1. REGISTRATION
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register(string? role = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        var model = new RegisterViewModel();
        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<OrganizationType>(role, true, out var parsedRole))
        {
            model.Role = parsedRole;
        }

        return View(model);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!Enum.IsDefined(typeof(OrganizationType), model.Role))
        {
            ModelState.AddModelError(nameof(model.Role), _L["Msg_RoleInvalid"]);
            return View(model);
        }

        var existingUser = await _userManager.FindByEmailAsync(model.Email);
        if (existingUser != null)
        {
            ModelState.AddModelError(nameof(model.Email), _L["Msg_EmailExists"]);
            return View(model);
        }

        // Atomic creation of user and organization in a single transaction
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var user = new ApplicationUser
            {
                UserName = model.Email.Trim().ToLowerInvariant(),
                Email = model.Email.Trim().ToLowerInvariant(),
                FullName = model.FullName.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                EmailConfirmed = false
            };

            var userResult = await _userManager.CreateAsync(user, model.Password);
            if (!userResult.Succeeded)
            {
                foreach (var error in userResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                await transaction.RollbackAsync();
                return View(model);
            }

            // Assign role corresponding to selected OrganizationType
            var roleName = model.Role.ToString();
            var roleResult = await _userManager.AddToRoleAsync(user, roleName);
            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                await transaction.RollbackAsync();
                return View(model);
            }

            // Create initial 1:1 Organization profile (VerificationStatus = Unverified)
            var organization = new Organization
            {
                OwnerUserId = user.Id,
                Type = model.Role,
                Name = model.OrganizationName.Trim(),
                City = model.City.Trim(),
                ContactPhone = model.PhoneNumber.Trim(),
                VerificationStatus = VerificationStatus.Unverified,
                CreatedAt = DateTime.UtcNow
            };

            _context.Organizations.Add(organization);
            await _context.SaveChangesAsync();

            // Commit the user + organization creation together
            await transaction.CommitAsync();

            _logger.LogInformation("New user {Email} registered as {Role} with organization {OrgName} (ID: {OrgId})",
                user.Email, roleName, organization.Name, organization.Id);

            // Generate email confirmation token and send email
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var callbackUrl = Url.Action(
                action: nameof(ConfirmEmail),
                controller: "Account",
                values: new { userId = user.Id, token },
                protocol: Request.Scheme);

            var emailBody = $@"
                <div style='font-family: Segoe UI, Tahoma, sans-serif; max-width: 600px; margin: 0 auto; padding: 24px; border: 1px solid #e1e6e2; border-radius: 12px; background-color: #fffdfa; color: #202824;'>
                    <h2 style='color: #153d35; margin-top: 0;'>Welcome to SILA (صِلة)</h2>
                    <p>Hello <strong>{System.Net.WebUtility.HtmlEncode(user.FullName)}</strong>,</p>
                    <p>Thank you for registering <strong>{System.Net.WebUtility.HtmlEncode(organization.Name)}</strong> as a <strong>{organization.Type}</strong> on SILA — Egypt's fashion supply network.</p>
                    <p>To activate your account and proceed with verification, please confirm your email address by clicking the button below:</p>
                    <p style='margin: 32px 0;'>
                        <a href='{callbackUrl}' style='display: inline-block; background-color: #153d35; color: #ffffff; text-decoration: none; padding: 12px 28px; border-radius: 8px; font-weight: bold;'>Confirm Email Address</a>
                    </p>
                    <p style='color: #68736e; font-size: 13px; line-height: 1.5;'>If the button does not work, copy and paste this URL into your browser:<br/><a href='{callbackUrl}' style='color: #153d35;'>{callbackUrl}</a></p>
                    <hr style='border: none; border-top: 1px solid #e1e6e2; margin: 24px 0;'/>
                    <p style='color: #68736e; font-size: 12px; margin-bottom: 0;'>If you did not register for an account on SILA, please ignore this email.</p>
                </div>";

            await _emailSender.SendEmailAsync(user.Email, "Confirm your email — SILA", emailBody);

            TempData["RegisteredEmail"] = user.Email;
            return RedirectToAction(nameof(EmailConfirmationSent));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Failed to complete atomic registration for {Email}", model.Email);
            ModelState.AddModelError(string.Empty, _L["Msg_RegUnexpected"]);
            return View(model);
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult EmailConfirmationSent()
    {
        ViewBag.Email = TempData["RegisteredEmail"] as string ?? string.Empty;
        return View();
    }

    // ─────────────────────────────────────────────────────────────
    // 2. EMAIL CONFIRMATION
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(string? userId, string? token)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
        {
            ViewBag.IsSuccess = false;
            ViewBag.Message = _L["Msg_InvalidConfirmLink"];
            return View();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            ViewBag.IsSuccess = false;
            ViewBag.Message = _L["Msg_UserNotFound"];
            return View();
        }

        if (user.EmailConfirmed)
        {
            ViewBag.IsSuccess = true;
            ViewBag.Message = _L["Msg_AlreadyConfirmed"];
            return View();
        }

        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (result.Succeeded)
        {
            _logger.LogInformation("Email confirmed successfully for user {Email}", user.Email);
            ViewBag.IsSuccess = true;
            ViewBag.Message = _L["Msg_ConfirmSuccess"];
        }
        else
        {
            _logger.LogWarning("Email confirmation failed for user {Email}: {Errors}",
                user.Email, string.Join(", ", result.Errors.Select(e => e.Description)));
            ViewBag.IsSuccess = false;
            ViewBag.Message = _L["Msg_ConfirmInvalid"];
        }

        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResendConfirmationEmail()
    {
        return View(new ResendConfirmationEmailViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendConfirmationEmail(ResendConfirmationEmailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim().ToLowerInvariant());
        if (user == null)
        {
            // Do not reveal that user does not exist
            TempData["RegisteredEmail"] = model.Email;
            return RedirectToAction(nameof(EmailConfirmationSent));
        }

        if (user.EmailConfirmed)
        {
            TempData["InfoMessage"] = _L["Msg_InfoAlreadyConfirmed"];
            return RedirectToAction(nameof(Login));
        }

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var callbackUrl = Url.Action(
            action: nameof(ConfirmEmail),
            controller: "Account",
            values: new { userId = user.Id, token },
            protocol: Request.Scheme);

        var emailBody = $@"
            <div style='font-family: Segoe UI, Tahoma, sans-serif; max-width: 600px; margin: 0 auto; padding: 24px; border: 1px solid #e1e6e2; border-radius: 12px; background-color: #fffdfa; color: #202824;'>
                <h2 style='color: #153d35; margin-top: 0;'>Confirm your SILA Account</h2>
                <p>Hello <strong>{System.Net.WebUtility.HtmlEncode(user.FullName)}</strong>,</p>
                <p>You requested a new confirmation link for your SILA account. Please click the button below to verify your email address:</p>
                <p style='margin: 32px 0;'>
                    <a href='{callbackUrl}' style='display: inline-block; background-color: #153d35; color: #ffffff; text-decoration: none; padding: 12px 28px; border-radius: 8px; font-weight: bold;'>Confirm Email Address</a>
                </p>
                <p style='color: #68736e; font-size: 13px;'>If the button does not work, use this URL:<br/><a href='{callbackUrl}' style='color: #153d35;'>{callbackUrl}</a></p>
            </div>";

        await _emailSender.SendEmailAsync(user.Email!, "Confirm your email — SILA", emailBody);

        TempData["RegisteredEmail"] = user.Email;
        return RedirectToAction(nameof(EmailConfirmationSent));
    }

    // ─────────────────────────────────────────────────────────────
    // 3. LOGIN & LOGOUT
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null)
            {
                return await RedirectToRoleHomeAsync(currentUser, returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(normalizedEmail);
        if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
        {
            ModelState.AddModelError(string.Empty, _L["Msg_InvalidCreds"]);
            return View(model);
        }

        if (!user.EmailConfirmed)
        {
            ModelState.AddModelError(string.Empty, _L["Msg_UnconfirmedEmailLogin"]);
            ViewBag.UnconfirmedEmail = user.Email;
            ViewBag.ShowResendConfirmation = true;
            return View(model);
        }

        await _signInManager.SignInAsync(user, isPersistent: model.RememberMe);
        _logger.LogInformation("User {Email} logged in successfully", user.Email);

        var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerUserId == user.Id);
        if (org != null && org.VerificationStatus == VerificationStatus.Unverified)
        {
            TempData["UnverifiedNotice"] = _L["Msg_UnverifiedNoticeBanner"];
        }

        return await RedirectToRoleHomeAsync(user, returnUrl);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> UnverifiedNotice()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var org = await _context.Organizations.FirstOrDefaultAsync(o => o.OwnerUserId == user.Id);
        ViewBag.OrganizationName = org?.Name ?? "Your Organization";
        ViewBag.Role = org?.Type.ToString() ?? "Business";
        ViewBag.VerificationStatus = org?.VerificationStatus ?? VerificationStatus.Unverified;
        ViewBag.VerificationNote = org?.VerificationNote;

        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User signed out");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    // ─────────────────────────────────────────────────────────────
    // 4. ROLE REDIRECTION HELPER
    // ─────────────────────────────────────────────────────────────

    private async Task<IActionResult> RedirectToRoleHomeAsync(ApplicationUser user, string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Contains("Admin"))
        {
            return RedirectToAction("Index", "Admin");
        }

        if (roles.Contains("Brand") || roles.Contains("Factory") || roles.Contains("Supplier"))
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return RedirectToAction("Index", "Home");
    }
}

