using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TeamFlow.Core.Enums;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.MVC.ViewModels.Project;

namespace TeamFlow.MVC.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly INotificationService _notificationService;
        private readonly IActivityLogService _activityLogService;
        private readonly IEmailService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProjectsController(
            IProjectService projectService,
            INotificationService notificationService,
            IActivityLogService activityLogService,
            IEmailService emailService,
            UserManager<ApplicationUser> userManager)
        {
            _projectService = projectService;
            _notificationService = notificationService;
            _activityLogService = activityLogService;
            _emailService = emailService;
            _userManager = userManager;
        }
        // ─────────────────────────────────────────────
        // GET: /Project/Index
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var projects = await _projectService.GetUserProjectsAsync(currentUser.Id);
            return View(projects);

        }

        // ─────────────────────────────────────────────
        // GET: /Project/Create
        // ─────────────────────────────────────────────
        [Authorize(Roles = "Admin,ProjectManager")]
        public IActionResult Create()
        {
            return View(new CreateProjectViewModel());
        }

        // ─────────────────────────────────────────────
        // POST: /Project/Create
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> Create(CreateProjectViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var project = new Project
            {
                Name = model.Name,
                Description = model.Description,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Status = ProjectStatus.Active,
                CreatedAt = DateTime.UtcNow,
                CreatedById = currentUser.Id
            };

            // Validate dates
            if (!project.IsValid(out var error))
            {
                ModelState.AddModelError("", error ?? "Invalid project data");
                return View(model);
            }

            await _projectService.CreateProjectAsync(project, currentUser.Id);

            // Log activity
            await _activityLogService.LogActivityAsync(
                currentUser.Id,
                $"created project",
                "Project",
                project.Id,
                project.Id
            );

            TempData["Success"] = "Project created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────
        // GET: /Project/Details/{id}
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var project = await _projectService.GetProjectDetailsWithTasksAsync(id);
            if (project == null) return NotFound();

            // Only members or creator can view
            bool hasAccess = project.Members.Any(m => m.UserId == currentUser.Id)
                             || project.CreatedById == currentUser.Id;
            if (!hasAccess) return Forbid();

            var memberIds = project.Members
                        .Select(m => m.UserId)
                        .ToList();

            var availableUsers = _userManager.Users
                .Where(u => u.Id != currentUser.Id && !memberIds.Contains(u.Id))
                .ToList();

            var userRole = await _projectService.GetUserRoleInProjectAsync(id, currentUser.Id);
            var isAdmin = await _projectService.IsUserAdminInProjectAsync(id, currentUser.Id);
            var isProjectManager = await _projectService.IsUserProjectManagerInProjectAsync(id, currentUser.Id);

            var viewModel = new ProjectDetailsViewModel
            {
                Project = project,
                CurrentUserId = currentUser.Id,
                IsCreator = project.CreatedById == currentUser.Id,
                AvailableUsers = availableUsers,
                UserRole = userRole,
                IsAdmin = isAdmin,
                IsProjectManager = isProjectManager
            };

            return View(viewModel);
        }

        // ─────────────────────────────────────────────
        // GET: /Project/Edit/{id}
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null) return NotFound();

            // Only Admin or creator (who is Admin) can edit
            bool isAdmin = await _projectService.IsUserAdminInProjectAsync(id, currentUser.Id);
            
            // Also check for global admin role
            bool isSystemAdmin = User.IsInRole("Admin");
            
            if (!isAdmin && !isSystemAdmin) return Forbid();

            var model = new EditProjectViewModel
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Status = project.Status
            };

            return View(model);
        }

        // ─────────────────────────────────────────────
        // POST: /Project/Edit/{id}
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditProjectViewModel model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null) return NotFound();

            // Only Admin or creator can edit
            bool isAdmin = await _projectService.IsUserAdminInProjectAsync(id, currentUser.Id);
            bool isSystemAdmin = User.IsInRole("Admin");
            
            if (!isAdmin && !isSystemAdmin) return Forbid();

            // Validate date changes
            var tempProject = new Project
            {
                StartDate = model.StartDate,
                EndDate = model.EndDate
            };

            if (!tempProject.IsValid(out var error))
            {
                ModelState.AddModelError("", error ?? "Invalid project data");
                return View(model);
            }

            project.Name = model.Name;
            project.Description = model.Description;
            project.StartDate = model.StartDate;
            project.EndDate = model.EndDate;
            project.Status = model.Status;

            await _projectService.UpdateProjectAsync(project);

            // Log activity
            await _activityLogService.LogActivityAsync(
                currentUser.Id,
                $"updated project",
                "Project",
                id,
                id
            // Log activity
            await _activityLogService.LogActivityAsync(
                currentUser.Id,
                $"deleted project: {project.Name}",
                "Project",
                id,
                id
            );

            );

            TempData["Success"] = "Project updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }

        // ─────────────────────────────────────────────
        // POST: /Project/Delete/{id}
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null) return NotFound();

            await _projectService.DeleteProjectAsync(id);

            TempData["Success"] = "Project deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────
        // POST: /Project/AddMember
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMember(int projectId, string userId,
            MemberRole role = MemberRole.Member)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var project = await _projectService.GetProjectByIdAsync(projectId);
            if (project == null) return NotFound();

            // Only Admin or ProjectManager can add members
            bool isAuthorized = await _projectService.IsUserProjectManagerInProjectAsync(projectId, currentUser.Id);
            if (!isAuthorized) return Forbid();

            var userToAdd = await _userManager.FindByIdAsync(userId);
            if (userToAdd == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Details), new { id = projectId });
            }

            bool alreadyMember = await _projectService.IsUserMemberAsync(projectId, userId);
            if (alreadyMember)
            {
                TempData["Error"] = "User is already a member of this project.";
                return RedirectToAction(nameof(Details), new { id = projectId });
            }

            await _projectService.AddMemberAsync(projectId, userId, role);

            // Notify the added user (Link ready for SignalR in Phase 8)
            // Log activity
            await _activityLogService.LogActivityAsync(
                currentUser.Id,
                $"added {userToAdd.FullName} as {role}",
                "ProjectMember",
                null,
                projectId
            );

            // Send email notification
            if (!string.IsNullOrEmpty(userToAdd.Email))
            {
                await _emailService.SendNotificationAsync(
                    userToAdd.Email,
                    "Added to Project",
                    $"You have been added to project <strong>{project.Name}</strong> as <strong>{role}</strong>.",
                    Url.Action("Details", "Project", new { id = projectId }, "https") ?? ""
                );
            }

            await _notificationService.CreateNotificationAsync(new Notification
            {
                UserId = userId,
                Message = $"You have been added to project: {project.Name}",
                Link = Url.Action("Details", "Project", new { id = projectId }),
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            });

            TempData["Success"] = $"{userToAdd.FullName} added successfully!";
            return RedirectToAction(nameof(Details), new { id = projectId });
        }

        // ─────────────────────────────────────────────
        // POST: /Project/RemoveMember
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        publ// Log activity
            await _activityLogService.LogActivityAsync(
                currentUser.Id,
                $"removed member from project",
                "ProjectMember",
                null,
                projectId
            );

            ic async Task<IActionResult> RemoveMember(int projectId, string userId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var project = await _projectService.GetProjectByIdAsync(projectId);
            if (project == null) return NotFound();

            // Only Admin or ProjectManager can remove members
            bool isAuthorized = await _projectService.IsUserProjectManagerInProjectAsync(projectId, currentUser.Id);
            if (!isAuthorized) return Forbid();

            if (userId == currentUser.Id)
            {
                TempData["Error"] = "You cannot remove yourself from the project.";
                return RedirectToAction(nameof(Details), new { id = projectId });
            }

            await _projectService.RemoveMemberAsync(projectId, userId);

            TempData["Success"] = "Member removed successfully!";
            return RedirectToAction(nameof(Details), new { id = projectId });
        }

        public IActionResult Kanban()
        {
            return View();
        }
    }
}
