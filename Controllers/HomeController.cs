
// App #1 - Atlas TaskFlow
// Sprint 7 - Login and Registration

using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

using Atlas_TaskFlow_App.Data;
using Atlas_TaskFlow_App.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace Atlas_TaskFlow_App.Controllers
{
    public class HomeController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        private readonly UserManager<IdentityUser> _userManager;

        private readonly UserSettingsDataContext _settingsDb;

        private readonly IConfiguration _configuration;

        private readonly IEmailSender _emailSender;

        private readonly ILogger<HomeController> _logger;


        // =====================================
        // 1. CONSTRUCTOR
        // =====================================

        public HomeController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            UserSettingsDataContext settingsDb,
            IConfiguration configuration,
            IEmailSender emailSender,
            ILogger<HomeController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _settingsDb = settingsDb;
            _configuration = configuration;
            _emailSender = emailSender;
            _logger = logger;
        }


        // =====================================
        // 2. SHOW LOGIN PAGE
        // =====================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(
                    "Index", "Dashboard");
            }

            return View();
        }


        // =====================================
        // 3. LOGIN
        // =====================================

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string email,
            string password,
            bool rememberMe)
        {
            ViewData["Email"] = email;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewData["LoginError"] =
                    "Please enter your email and password.";

                return View("Index");
            }

            var user = await _userManager.FindByEmailAsync(
                email.Trim());

            if (user == null)
            {
                ViewData["LoginError"] =
                    "Invalid email or password.";

                return View("Index");
            }

            var result =
                await _signInManager.PasswordSignInAsync(
                    user,
                    password,
                    rememberMe,
                    lockoutOnFailure: true
                );

            if (result.Succeeded)
            {
                var userRoles =
                    await _userManager.GetRolesAsync(user);

                if (userRoles.Count == 0)
                {
                    var roleResult =
                        await _userManager.AddToRoleAsync(
                            user, "Member");

                    if (!roleResult.Succeeded)
                    {
                        await _signInManager.SignOutAsync();

                        ViewData["LoginError"] =
                            "Could not set up your account role.";

                        return View("Index");
                    }

                    await _signInManager.RefreshSignInAsync(user);
                }

                return RedirectToAction(
                    "Index", "Dashboard");
            }

            if (result.IsNotAllowed)
            {
                ViewData["LoginError"] =
                    "Your account is not confirmed. " +
                    "Please confirm your email first.";
            }
            else if (result.IsLockedOut)
            {
                ViewData["LoginError"] =
                    "Your account is temporarily locked. " +
                    "Please try again later.";
            }
            else if (result.RequiresTwoFactor)
            {
                ViewData["LoginError"] =
                    "Two-factor sign-in is required. " +
                    "Use the standard Identity login page.";
            }
            else
            {
                ViewData["LoginError"] =
                    "Invalid email or password.";
            }

            return View("Index");
        }


        // =====================================
        // 4. SHOW REGISTRATION PAGE
        // =====================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(
                    "Index", "Dashboard");
            }

            return View(new RegisterViewModel());
        }


        // =====================================
        // 5. REGISTER NEW ACCOUNT
        // =====================================

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            RegisterViewModel model)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(
                    "Index", "Dashboard");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.FullName = model.FullName.Trim();
            model.Email = model.Email.Trim();

            if (model.FullName.Length < 2)
            {
                ModelState.AddModelError(
                    nameof(model.FullName),
                    "Please enter your full name.");

                return View(model);
            }


            // Validate account type.

            if (model.AccountType != "Admin" &&
                model.AccountType != "Member")
            {
                ModelState.AddModelError(
                    nameof(model.AccountType),
                    "Invalid account type.");

                return View(model);
            }


            // =================================
            // 6. VERIFY ADMIN INVITATION CODE
            // =================================

            if (model.AccountType == "Admin")
            {
                string? expectedCode =
                    _configuration["Registration:AdminCode"];

                if (string.IsNullOrWhiteSpace(expectedCode) ||
                    string.IsNullOrWhiteSpace(model.AdminCode) ||
                    !SecureCodeEquals(
                        model.AdminCode,
                        expectedCode))
                {
                    ModelState.AddModelError(
                        nameof(model.AdminCode),
                        "Invalid administrator invitation code.");

                    _logger.LogWarning(
                        "Administrator registration rejected.");

                    return View(model);
                }
            }


            // =================================
            // 7. CREATE IDENTITY ACCOUNT
            // =================================

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true
            };

            var result =
                await _userManager.CreateAsync(
                    user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }


            // =================================
            // 8. SAVE ACCOUNT ROLE
            // =================================

            var roleResult =
                await _userManager.AddToRoleAsync(
                    user, model.AccountType);

            if (!roleResult.Succeeded)
            {
                await CleanupAccountAsync(user);

                ModelState.AddModelError(
                    string.Empty,
                    "Could not configure your account.");

                return View(model);
            }


            // =================================
            // 9. SAVE FULL NAME AND PROFILE
            // =================================

            var profile = new UserSettings
            {
                UserId = user.Id,

                FullName = model.FullName,

                TimeZone = "America/New_York",

                EmailAlerts = true,
                TaskReminders = true,
                TeamUpdates = true,
                WeeklySummary = false,

                UpdatedAt = DateTime.UtcNow
            };

            try
            {
                _settingsDb.UserSettings.Add(profile);

                await _settingsDb.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Could not save registration profile.");

                await CleanupAccountAsync(user);

                ModelState.AddModelError(
                    string.Empty,
                    "Registration could not be completed.");

                return View(model);
            }


            // =================================
            // 10. EMAIL CONFIRMATION
            // =================================

            try
            {
                string code = await _userManager
                    .GenerateEmailConfirmationTokenAsync(user);

                code = WebEncoders.Base64UrlEncode(
                    Encoding.UTF8.GetBytes(code));

                string? callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new
                    {
                        area = "Identity",
                        userId = user.Id,
                        code = code,
                        returnUrl = "/"
                    },
                    protocol: Request.Scheme
                );

                if (callbackUrl == null)
                {
                    throw new InvalidOperationException(
                        "Could not create confirmation link.");
                }

                await _emailSender.SendEmailAsync(
                    model.Email,
                    "Confirm your Atlas TaskFlow account",
                    "Please confirm your account by " +
                    "<a href=\"" +
                    HtmlEncoder.Default.Encode(callbackUrl) +
                    "\">clicking here</a>."
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Confirmation email could not be sent.");

                TempData["RegistrationSuccess"] =
                    "Account created. Please request a new " +
                    "confirmation email.";

                return RedirectToAction(nameof(Index));
            }

            _logger.LogInformation(
                "New Atlas account created. Role: {Role}",
                model.AccountType);

            TempData["RegistrationSuccess"] =
                "Account created successfully! " +
                "Please confirm your email before signing in.";

            return RedirectToAction(nameof(Index));
        }


        // =====================================
        // 11. SECURE CODE COMPARISON
        // =====================================

        private static bool SecureCodeEquals(
            string suppliedCode,
            string expectedCode)
        {
            byte[] suppliedHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(suppliedCode));

            byte[] expectedHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(expectedCode));

            return CryptographicOperations.FixedTimeEquals(
                suppliedHash,
                expectedHash);
        }


        // =====================================
        // 12. CLEAN UP INCOMPLETE ACCOUNT
        // =====================================

        private async Task CleanupAccountAsync(
            IdentityUser user)
        {
            try
            {
                var result =
                    await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    _logger.LogCritical(
                        "Account cleanup failed for {UserId}.",
                        user.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    ex,
                    "Incomplete account cleanup failed.");
            }
        }


        // =====================================
        // 13. ACCESS DENIED
        // =====================================

        [Authorize]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return Content(
                "Access Denied. You need Admin " +
                "permission to open this page.");
        }


        // =====================================
        // 14. PRIVACY
        // =====================================

        public IActionResult Privacy()
        {
            return View();
        }


        // =====================================
        // 15. ERROR
        // =====================================

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
