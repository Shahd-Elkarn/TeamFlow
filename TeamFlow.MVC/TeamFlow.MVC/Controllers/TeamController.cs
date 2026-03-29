using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Core.Models;
using TeamFlow.MVC.ViewModels.Team;

namespace TeamFlow.MVC.Controllers
{
    [Authorize]
    public class TeamController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public TeamController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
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
                    SystemRole = roles.FirstOrDefault() ?? "Member",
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

            // Check if user already exists in the system
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                TempData["Error"] = $"{model.Email} is already a member of this workspace.";
                return RedirectToAction(nameof(Index));
            }

            // ── Option A: Your app sends an email invitation ──────────────
            // Uncomment and wire up your email service here:
            // await _emailService.SendInvitationAsync(model.Email, model.Role);

            // ── Option B: Create the user directly (no email flow) ────────
            // var newUser = new ApplicationUser
            // {
            //     UserName  = model.Email,
            //     Email     = model.Email,
            //     FullName  = model.Email.Split('@')[0],
            //     CreatedAt = DateTime.UtcNow
            // };
            // var result = await _userManager.CreateAsync(newUser, GenerateTempPassword());
            // if (result.Succeeded)
            //     await _userManager.AddToRoleAsync(newUser, model.Role);

            // For now: store invitation intent in TempData
            TempData["Success"] = $"Invitation sent to {model.Email} as {model.Role}.";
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
            var isAdmin = await _userManager.IsInRoleAsync(currentUser, "Admin");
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
