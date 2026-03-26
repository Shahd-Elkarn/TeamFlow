using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TeamFlow.Core.Enums;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.MVC.ViewModels.Project;

namespace TeamFlow.MVC.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly INotificationService _notificationService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProjectsController(
            IProjectService projectService,
            INotificationService notificationService,
            UserManager<ApplicationUser> userManager)
        {
            _projectService = projectService;
            _notificationService = notificationService;
            _userManager = userManager;
        }
        // ─────────────────────────────────────────────
        // GET: /Project/Index
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            //var currentUser = await _userManager.GetUserAsync(User);
            //if (currentUser == null) return RedirectToAction("Login", "Account");

            //var projects = await _projectService.GetUserProjectsAsync(currentUser.Id);
            //return View(projects);
            return View();
        }

        // ─────────────────────────────────────────────
        // GET: /Project/Create
        // ─────────────────────────────────────────────
        public IActionResult Create()
        {
            return View(new CreateProjectViewModel());
        }

        // ─────────────────────────────────────────────
        // POST: /Project/Create
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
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

            await _projectService.CreateProjectAsync(project, currentUser.Id);

            TempData["Success"] = "Project created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────
        // GET: /Project/Details/{id}
        // ─────────────────────────────────────────────
        //public async Task<IActionResult> Details(int id)
        //{
        //    var currentUser = await _userManager.GetUserAsync(User);
        //    if (currentUser == null) return RedirectToAction("Login", "Account");

        //    var project = await _projectService.GetProjectWithDetailsAsync(id);
        //    if (project == null) return NotFound();

        //    // Only members or creator can view
        //    bool hasAccess = project.Members.Any(m => m.UserId == currentUser.Id)
        //                     || project.CreatedById == currentUser.Id;
        //    if (!hasAccess) return Forbid();

        //    var availableUsers = _userManager.Users
        //        .Where(u => u.Id != currentUser.Id
        //                 && !project.Members.Any(m => m.UserId == u.Id))
        //        .ToList();

        //    var viewModel = new ProjectDetailsViewModel
        //    {
        //        Project = project,
        //        CurrentUserId = currentUser.Id,
        //        IsCreator = project.CreatedById == currentUser.Id,
        //        AvailableUsers = availableUsers
        //    };

        //    return View(viewModel);
        //}

        // ─────────────────────────────────────────────
        // GET: /Project/Edit/{id}
        // ─────────────────────────────────────────────
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var currentUser = await _userManager.GetUserAsync(User);
        //    if (currentUser == null) return RedirectToAction("Login", "Account");

        //    var project = await _projectService.GetProjectByIdAsync(id);
        //    if (project == null) return NotFound();

        //    if (project.CreatedById != currentUser.Id) return Forbid();

        //    var model = new EditProjectViewModel
        //    {
        //        Id = project.Id,
        //        Name = project.Name,
        //        Description = project.Description,
        //        StartDate = project.StartDate,
        //        EndDate = project.EndDate,
        //        Status = project.Status
        //    };

        //    return View(model);
        //}

        // ─────────────────────────────────────────────
        // POST: /Project/Edit/{id}
        // ─────────────────────────────────────────────
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, EditProjectViewModel model)
        //{
        //    if (id != model.Id) return BadRequest();

        //    if (!ModelState.IsValid)
        //        return View(model);

        //    var currentUser = await _userManager.GetUserAsync(User);
        //    if (currentUser == null) return RedirectToAction("Login", "Account");

        //    var project = await _projectService.GetProjectByIdAsync(id);
        //    if (project == null) return NotFound();

        //    if (project.CreatedById != currentUser.Id) return Forbid();

        //    project.Name = model.Name;
        //    project.Description = model.Description;
        //    project.StartDate = model.StartDate;
        //    project.EndDate = model.EndDate;
        //    project.Status = model.Status;

        //    await _projectService.UpdateProjectAsync(project);

        //    TempData["Success"] = "Project updated successfully!";
        //    return RedirectToAction(nameof(Details), new { id });
        //}

        // ─────────────────────────────────────────────
        // POST: /Project/Delete/{id}
        // ─────────────────────────────────────────────
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var currentUser = await _userManager.GetUserAsync(User);
        //    if (currentUser == null) return RedirectToAction("Login", "Account");

        //    var project = await _projectService.GetProjectByIdAsync(id);
        //    if (project == null) return NotFound();

        //    if (project.CreatedById != currentUser.Id) return Forbid();

        //    await _projectService.DeleteProjectAsync(id);

        //    TempData["Success"] = "Project deleted successfully!";
        //    return RedirectToAction(nameof(Index));
        //}

        // ─────────────────────────────────────────────
        // POST: /Project/AddMember
        // ─────────────────────────────────────────────
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AddMember(int projectId, string userId,
        //    MemberRole role = MemberRole.Member)
        //{
        //    var currentUser = await _userManager.GetUserAsync(User);
        //    if (currentUser == null) return RedirectToAction("Login", "Account");

        //    var project = await _projectService.GetProjectByIdAsync(projectId);
        //    if (project == null) return NotFound();

        //    if (project.CreatedById != currentUser.Id) return Forbid();

        //    var userToAdd = await _userManager.FindByIdAsync(userId);
        //    if (userToAdd == null)
        //    {
        //        TempData["Error"] = "User not found.";
        //        return RedirectToAction(nameof(Details), new { id = projectId });
        //    }

        //    bool alreadyMember = await _projectService.IsUserMemberAsync(projectId, userId);
        //    if (alreadyMember)
        //    {
        //        TempData["Error"] = "User is already a member of this project.";
        //        return RedirectToAction(nameof(Details), new { id = projectId });
        //    }

        //    await _projectService.AddMemberAsync(projectId, userId, role);

        //    // Notify the added user (Link ready for SignalR in Phase 8)
        //    await _notificationService.CreateAsync(new Notification
        //    {
        //        UserId = userId,
        //        Message = $"You have been added to project: {project.Name}",
        //        Link = Url.Action("Details", "Project", new { id = projectId }),
        //        CreatedAt = DateTime.UtcNow,
        //        IsRead = false
        //    });

        //    TempData["Success"] = $"{userToAdd.FullName} added successfully!";
        //    return RedirectToAction(nameof(Details), new { id = projectId });
        //}

        // ─────────────────────────────────────────────
        // POST: /Project/RemoveMember
        // ─────────────────────────────────────────────
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> RemoveMember(int projectId, string userId)
        //{
        //    var currentUser = await _userManager.GetUserAsync(User);
        //    if (currentUser == null) return RedirectToAction("Login", "Account");

        //    var project = await _projectService.GetProjectByIdAsync(projectId);
        //    if (project == null) return NotFound();

        //    if (project.CreatedById != currentUser.Id) return Forbid();

        //    if (userId == currentUser.Id)
        //    {
        //        TempData["Error"] = "You cannot remove yourself as the creator.";
        //        return RedirectToAction(nameof(Details), new { id = projectId });
        //    }

        //    await _projectService.RemoveMemberAsync(projectId, userId);

        //    TempData["Success"] = "Member removed successfully!";
        //    return RedirectToAction(nameof(Details), new { id = projectId });
        //}

        public IActionResult Kanban()
        {
            return View();
        }
    }
}
