using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeamFlow.Core.Constants;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.MVC.ViewModels;

namespace TeamFlow.MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IActivityLogService _activityLogService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IActivityLogService activityLogService,
            IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _activityLogService = activityLogService;
            _webHostEnvironment = webHostEnvironment;
        }

        // ─── Register ────────────────────────────────────────────

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity!.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check if email already exists
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "This email is already registered");
                return View(model);
            }

            // Check if username already exists
            var existingUsername = await _userManager.FindByNameAsync(model.UserName);
            if (existingUsername != null)
            {
                ModelState.AddModelError("UserName", "This username is already taken");
                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                AvatarUrl = model.AvatarUrl ?? ApplicationConstants.DEFAULT_AVATAR_URL,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            // Assign default "Member" role
            if (await _roleManager.RoleExistsAsync(ApplicationConstants.ROLE_MEMBER))
                await _userManager.AddToRoleAsync(user, ApplicationConstants.ROLE_MEMBER);

            // Sign in immediately after registration
            await SignInWithClaimsAsync(user);

            TempData["SuccessMessage"] = $"Welcome {user.FullName}! Your account has been created successfully.";
            return RedirectToAction("Index", "Home");
        }

        // ─── Login ───────────────────────────────────────────────

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity!.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password");
                return View(model);
            }

            var result = await _signInManager.CheckPasswordSignInAsync(
                user, model.Password, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password");
                return View(model);
            }

            await SignInWithClaimsAsync(user, model.RememberMe);

            // Removed success message to prevent showing "Welcome back" on login page

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // ─── Logout ──────────────────────────────────────────────

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // ─── Access Denied ───────────────────────────────────────

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // ─── Profile ──────────────────────────────────────────────

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile(string? userId = null)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login");

            // If no userId provided, show current user's profile
            if (string.IsNullOrEmpty(userId))
                userId = currentUser.Id;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            // Only allow viewing own profile or admins viewing others
            bool isAdmin = User.IsInRole(ApplicationConstants.ROLE_ADMIN);
            if (userId != currentUser.Id && !isAdmin)
                return Forbid();

            var roles = await _userManager.GetRolesAsync(user);

            ViewBag.Roles = roles;
            ViewBag.IsOwnProfile = (userId == currentUser.Id);
            ViewBag.IsAdmin = isAdmin;

            return View(user);
        }

        // ─── Edit Profile (GET) ───────────────────────────────────

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditProfile()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login");

            var model = new EditProfileViewModel
            {
                FullName = currentUser.FullName ?? string.Empty,
                Email = currentUser.Email ?? string.Empty,
                Bio = currentUser.Bio,
                AvatarUrl = currentUser.AvatarUrl
            };

            return View(model);
        }

        // ─── Edit Profile (POST) ──────────────────────────────────

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login");

            if (!ModelState.IsValid)
                return View(model);

            // Check if email changed and is already in use
            if (model.Email != currentUser.Email)
            {
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null && existingUser.Id != currentUser.Id)
                {
                    ModelState.AddModelError("Email", "This email is already in use");
                    return View(model);
                }
            }

            // Handle avatar upload
            if (model.AvatarFile != null && model.AvatarFile.Length > 0)
            {
                try
                {
                    if (model.AvatarFile.Length > ApplicationConstants.MAX_AVATAR_FILE_SIZE)
                    {
                        ModelState.AddModelError("AvatarFile", "Avatar must be less than 2MB");
                        return View(model);
                    }

                    var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif" };
                    if (!allowedTypes.Contains(model.AvatarFile.ContentType))
                    {
                        ModelState.AddModelError("AvatarFile", "Avatar must be a valid image (JPEG, PNG, GIF)");
                        return View(model);
                    }

                    // Save avatar to wwwroot/uploads
                    var uploadsDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "avatars");
                    Directory.CreateDirectory(uploadsDir);

                    var fileName = $"{currentUser.Id}_{Guid.NewGuid()}{Path.GetExtension(model.AvatarFile.FileName)}";
                    var filePath = Path.Combine(uploadsDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.AvatarFile.CopyToAsync(stream);
                    }

                    model.AvatarUrl = $"/uploads/avatars/{fileName}";
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("AvatarFile", "Error uploading avatar: " + ex.Message);
                    return View(model);
                }
            }

            // Update user properties
            currentUser.FullName = model.FullName;
            currentUser.Email = model.Email;
            currentUser.NormalizedEmail = model.Email.ToUpper();
            currentUser.UserName = model.Email;
            currentUser.NormalizedUserName = model.Email.ToUpper();
            currentUser.Bio = model.Bio;
            if (!string.IsNullOrEmpty(model.AvatarUrl))
                currentUser.AvatarUrl = model.AvatarUrl;

            var result = await _userManager.UpdateAsync(currentUser);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            // Change password if provided
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                // For password change, we'll just set a new password
                // In production, you'd ask for current password first
                await _userManager.RemovePasswordAsync(currentUser);
                var changePasswordResult = await _userManager.AddPasswordAsync(
                    currentUser,
                    model.NewPassword
                );

                if (!changePasswordResult.Succeeded)
                {
                    foreach (var error in changePasswordResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                    return View(model);
                }
            }

            // Log activity
            await _activityLogService.LogActivityAsync(
                currentUser.Id,
                "updated profile",
                "User",
                null,
                null
            );

            // Re-sign in to update claims
            await SignInWithClaimsAsync(currentUser, true);

            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction(nameof(Profile));
        }

        // ─── Private Helpers ─────────────────────────────────────

        private async Task SignInWithClaimsAsync(ApplicationUser user, bool isPersistent = false)
        {
            // Get all user roles from database
            var roles = await _userManager.GetRolesAsync(user);
            
            var additionalClaims = new List<Claim>
            {
                new Claim("FullName",  user.FullName  ?? string.Empty),
                new Claim("AvatarUrl", user.AvatarUrl ?? "/images/default-avatar.svg")
            };
            
            // Add role claims
            foreach (var role in roles)
            {
                additionalClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            await _signInManager.SignInWithClaimsAsync(user, isPersistent, additionalClaims);
        }
    }
}