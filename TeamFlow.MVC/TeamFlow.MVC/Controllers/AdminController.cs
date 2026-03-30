using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Core.Constants;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;

namespace TeamFlow.MVC.Controllers
{
    [Authorize(Roles = ApplicationConstants.ROLE_ADMIN)]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IActivityLogService _activityLogService;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IActivityLogService activityLogService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _activityLogService = activityLogService;
        }

        // ─────────────────────────────────────────────
        // GET: /Admin/Users
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Users(string? searchEmail = null)
        {
            IQueryable<ApplicationUser> query = _userManager.Users;

            if (!string.IsNullOrEmpty(searchEmail))
            {
                query = query.Where(u => u.Email!.Contains(searchEmail) || u.FullName.Contains(searchEmail));
            }

            var users = await query.ToListAsync();
            var usersWithRoles = new List<(ApplicationUser User, IList<string> Roles)>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                usersWithRoles.Add((user, roles));
            }

            ViewBag.AvailableRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
            ViewBag.SearchEmail = searchEmail;

            return View(usersWithRoles);
        }

        // ─────────────────────────────────────────────
        // GET: /Admin/EditUserRole/{id}
        // ─────────────────────────────────────────────
        public async Task<IActionResult> EditUserRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var availableRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync() ?? new();

            ViewBag.User = user;
            ViewBag.CurrentRoles = roles;
            ViewBag.AvailableRoles = availableRoles;

            return View(user);
        }

        // ─────────────────────────────────────────────
        // POST: /Admin/UpdateUserRole
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(string userId, string[] selectedRoles)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            bool isUpdatingCurrentUser = (currentUserId == userId);

            // Get current roles
            var currentRoles = await _userManager.GetRolesAsync(user);

            // Remove roles that are not selected
            var rolesToRemove = currentRoles.Except(selectedRoles).ToList();
            if (rolesToRemove.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                if (!removeResult.Succeeded)
                {
                    TempData["Error"] = "Failed to remove some roles";
                    return RedirectToAction(nameof(EditUserRole), new { id = userId });
                }
            }

            // Add new roles
            var rolesToAdd = selectedRoles.Except(currentRoles).ToList();
            if (rolesToAdd.Any())
            {
                var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
                if (!addResult.Succeeded)
                {
                    TempData["Error"] = "Failed to add some roles";
                    return RedirectToAction(nameof(EditUserRole), new { id = userId });
                }
            }

            TempData["Success"] = $"User roles updated successfully! New roles: {string.Join(", ", selectedRoles)}";

            // Log activity
            var currentUserForLogging = await _userManager.GetUserAsync(User);
            if (currentUserForLogging != null)
            {
                await _activityLogService.LogActivityAsync(
                    currentUserForLogging.Id,
                    $"updated roles for {user.FullName ?? user.Email}: {string.Join(", ", selectedRoles)}",
                    "User",
                    null,
                    null
                );
            }

            // If updating the current user, force them to re-login to get fresh role claims
            if (isUpdatingCurrentUser)
            {
                // Sign out the current user
                await HttpContext.SignOutAsync();
                TempData["Info"] = "Your roles have been updated. Please login again to apply the changes.";
                return RedirectToAction("Login", "Account");
            }

            return RedirectToAction(nameof(Users));
        }

        // ─────────────────────────────────────────────
        // GET: /Admin/Dashboard
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Dashboard()
        {
            // Materialize users FIRST to avoid DataReader conflicts
            var users = await _userManager.Users.ToListAsync();
            var totalUsers = users.Count;
            var totalRoles = _roleManager.Roles.Count();

            var adminCount = 0;
            var pmCount = 0;
            var memberCount = 0;

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains(ApplicationConstants.ROLE_ADMIN))
                    adminCount++;
                if (roles.Contains(ApplicationConstants.ROLE_PROJECT_MANAGER))
                    pmCount++;
                if (roles.Contains(ApplicationConstants.ROLE_MEMBER))
                    memberCount++;
            }

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalRoles = totalRoles;
            ViewBag.AdminCount = adminCount;
            ViewBag.PMCount = pmCount;
            ViewBag.MemberCount = memberCount;

            return View();
        }
    }
}
