using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Core.Constants;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.MVC.ViewModels.Team;

namespace TeamFlow.MVC.Controllers
{
    
    [Authorize(Roles = $"{ApplicationConstants.ROLE_ADMIN},{ApplicationConstants.ROLE_PROJECT_MANAGER}")]
    public class TeamController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailService _emailService;
        private readonly IActivityLogService _activityLogService;

        public TeamController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IEmailService emailService,
            IActivityLogService activityLogService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _emailService = emailService;
            _activityLogService = activityLogService;
        }

        // ─────────────────────────────────────────────
        // GET: /Team/Index
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Index(int page = 1)
        {
            const int pageSize = 10;

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // Get all users except current
            var allUsers = await _userManager.Users
                .Where(u => u.Id != currentUser.Id)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            int totalMembers = allUsers.Count;

            // Paginate
            var pagedUsers = allUsers
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Build rows with role info
            var rows = new List<TeamMemberRow>();
            foreach (var user in pagedUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                rows.Add(new TeamMemberRow
                {
                    UserId = user.Id,
                    FullName = user.FullName ?? user.UserName ?? "Unknown",
                    Email = user.Email ?? string.Empty,
                    AvatarUrl = user.AvatarUrl,
                    SystemRole = roles.FirstOrDefault() ?? ApplicationConstants.ROLE_MEMBER,
                    ProjectCount = user.ProjectMembers?.Count ?? 0,
                    LastActive = user.LastSeen
                });
            }

            var viewModel = new TeamViewModel
            {
                Members = rows,
                TotalMembers = totalMembers,
                CurrentPage = page,
                PageSize = pageSize
            };

            return View(viewModel);
        }

        // ─────────────────────────────────────────────
        // POST: /Team/InviteMember
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> InviteMember(InviteMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please enter a valid email address.";
                return RedirectToAction(nameof(Index));
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // Check if user already exists in the system
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                TempData["Error"] = $"{model.Email} is already a member of this workspace.";
                return RedirectToAction(nameof(Index));
            }

            // Send invitation email
            var inviterName = currentUser.FullName ?? currentUser.UserName ?? "A colleague";
            var emailSent = await _emailService.SendInvitationAsync(model.Email, inviterName, model.Role);

            if (emailSent)
            {
                // Log activity
                await _activityLogService.LogActivityAsync(
                    currentUser.Id,
                    $"invited {model.Email} as {model.Role}",
                    "User",
                    null,
                    null
                );

                TempData["Success"] = $"Invitation sent to {model.Email} as {model.Role}. They will receive an email to join.";
            }
            else
            {
                TempData["Error"] = "Failed to send invitation email. Please check email configuration.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────
        // POST: /Team/ChangeRole
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(ChangeRoleViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // Only admins can change roles
            var isAdmin = await _userManager.IsInRoleAsync(currentUser, ApplicationConstants.ROLE_ADMIN);
            if (!isAdmin)
            {
                TempData["Error"] = "Only admins can change member roles.";
                return RedirectToAction(nameof(Index));
            }

            var targetUser = await _userManager.FindByIdAsync(model.UserId);
            if (targetUser == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            // Validate role exists
            var roleExists = await _roleManager.RoleExistsAsync(model.NewRole);
            if (!roleExists)
            {
                TempData["Error"] = $"Role '{model.NewRole}' does not exist.";
                return RedirectToAction(nameof(Index));
            // Log activity
            await _activityLogService.LogActivityAsync(
                currentUser.Id,
                $"changed {targetUser.FullName}'s role to {model.NewRole}",
                "User",
                null,
                null
            );

            }

            // Remove all current roles then assign new one
            var currentRoles = await _userManager.GetRolesAsync(targetUser);
            await _userManager.RemoveFromRolesAsync(targetUser, currentRoles);
            await _userManager.AddToRoleAsync(targetUser, model.NewRole);

            TempData["Success"] = $"{targetUser.FullName}'s role updated to {model.NewRole}.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────
        // POST: /Team/RemoveMember
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveMember(string userId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // Only admins can remove members
            var isAdmin = await _userManager.IsInRoleAsync(currentUser, "Admin");
            if (!isAdmin)
            {
                TempData["Error"] = "Only admins can remove workspace members.";
                return RedirectToAction(nameof(Index));
            }

            // Cannot remove yourself
            if (userId == currentUser.Id)
            {
                TempData["Error"] = "You cannot remove yourself from the workspace.";
                return RedirectToAction(nameof(Index));
            }

            var targetUser = await _userManager.FindByIdAsync(userId);
            if (targetUser == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            // Log activity
            await _activityLogService.LogActivityAsync(
                currentUser.Id,
                $"removed {targetUser.FullName} from workspace",
                "User",
                null,
                null
            );

            var result = await _userManager.DeleteAsync(targetUser);
            if (result.Succeeded)
            {
                TempData["Success"] = $"{targetUser.FullName} has been removed from the workspace.";
            }
            else
            {
                TempData["Error"] = "Failed to remove member. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
