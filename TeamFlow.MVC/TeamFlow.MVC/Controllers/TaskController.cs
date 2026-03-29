using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using TeamFlow.Core.Enums;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.MVC.Hubs;
using TeamFlow.MVC.ViewModels.Task;

namespace TeamFlow.MVC.Controllers
{
    [Authorize]
    public class TaskController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly IProjectService _projectService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<NotificationHub> _hubContext;
        public TaskController(ITaskService taskService,
            IProjectService projectService,
            UserManager<ApplicationUser> userManager,
            IHubContext<NotificationHub> hubContext)
        {
            _taskService = taskService;
            _projectService = projectService;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        // GET: /Tasks
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;

            var tasks = await _taskService.GetTasksByUserIdAsync(userId);

            return View(tasks);
        }
        // ─────────────────────────────────────────
        // GET: /Task/Kanban?projectId=1
        // ─────────────────────────────────────────
        public async Task<IActionResult> Kanban(int projectId)
        {
            var project = await _projectService.GetProjectByIdAsync(projectId);
            if (project is null) return NotFound();

            var userId = _userManager.GetUserId(User)!;

            var allTasks = (await _taskService.GetProjectTasksAsync(projectId)).ToList();


            var userTasks = allTasks
                .Where(t => t.AssignedToId == userId)
                .ToList();

            var members = await _projectService.GetProjectMembersAsync(projectId);

            var vm = new KanbanViewModel
            {
                ProjectId = projectId,
                ProjectName = project.Name,
                TodoTasks = userTasks.Where(t => t.Status == ProjectTaskStatus.ToDo).ToList(),
                InProgressTasks = userTasks.Where(t => t.Status == ProjectTaskStatus.InProgress).ToList(),
                InReviewTasks = userTasks.Where(t => t.Status == ProjectTaskStatus.InReview).ToList(),
                DoneTasks = userTasks.Where(t => t.Status == ProjectTaskStatus.Done).ToList(),
                TeamMembers = members.Select(m => m.User).ToList()
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET: /Task/Create?projectId=1
        // ─────────────────────────────────────────
        public async Task<IActionResult> Create(int projectId)
        {
            var members = await _projectService.GetProjectMembersAsync(projectId);
            ViewBag.Members = members.Select(m => m.User).ToList();

            var vm = new CreateTaskViewModel
            {
                ProjectId = projectId,
                DueDate = DateTime.Today.AddDays(7)
            };

            return View(vm);
        }

        // POST: /Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTaskViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var members = await _projectService.GetProjectMembersAsync(vm.ProjectId);
                ViewBag.Members = members.Select(m => m.User).ToList();
                return View(vm);
            }

            var currentUserId = _userManager.GetUserId(User)!;

            var task = new ProjectTask
            {
                Title = vm.Title,
                Description = vm.Description,
                Priority = vm.Priority,
                Status = ProjectTaskStatus.ToDo,
                DueDate = vm.DueDate,
                ProjectId = vm.ProjectId,
                AssignedToId = vm.AssignedToId,
                CreatedById = currentUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _taskService.CreateTaskAsync(task);

            // If a user was assigned, send notification
            //if (!string.IsNullOrEmpty(vm.AssignedToId))
            //    await _taskService.AssignTaskAsync(task.Id, vm.AssignedToId);

            if (!string.IsNullOrEmpty(vm.AssignedToId))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                var project = await _projectService.GetProjectByIdAsync(vm.ProjectId);

                await _hubContext.Clients
                    .Group(vm.AssignedToId)
                    .SendAsync("ReceiveNotification", new
                    {
                        message = $"{currentUser!.FullName} assigned task \"{task.Title}\" to you in project \"{project!.Name}\"",
                        link = Url.Action("Kanban", "Task", new { projectId = vm.ProjectId }),
                        projectName = project!.Name,
                        taskTitle = task.Title,
                        assignedBy = currentUser!.FullName
                    });
            }

            await _hubContext.Clients
                .Group($"project-{vm.ProjectId}")
                .SendAsync("TaskAdded", new
                {
                    taskId = task.Id,
                    title = task.Title,
                    priority = task.Priority.ToString(),
                    assignedTo = vm.AssignedToId,
                    status = "ToDo"
                });

            return RedirectToAction("Details", "Projects", new { id = vm.ProjectId });
        }

        // ─────────────────────────────────────────
        // GET: /Task/Edit/5
        // ─────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskService.GetTaskDetailsAsync(id);
            if (task is null) return NotFound();

            var members = await _projectService.GetProjectMembersAsync(task.ProjectId);
            ViewBag.Members = members.Select(m => m.User).ToList();

            var vm = new EditTaskViewModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                Status = task.Status,
                DueDate = task.DueDate ?? DateTime.Today.AddDays(7),
                AssignedToId = task.AssignedToId,
                ProjectId = task.ProjectId
            };

            return View(vm);
        }

        // POST: /Task/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditTaskViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var members = await _projectService.GetProjectMembersAsync(vm.ProjectId);
                ViewBag.Members = members.Select(m => m.User).ToList();
                return View(vm);
            }

            var task = await _taskService.GetTaskDetailsAsync(vm.Id);
            if (task is null) return NotFound();

            var previousAssignee = task.AssignedToId;

            task.Title = vm.Title;
            task.Description = vm.Description;
            task.Priority = vm.Priority;
            task.Status = vm.Status;
            task.DueDate = vm.DueDate;
            task.AssignedToId = vm.AssignedToId;

            await _taskService.UpdateTaskAsync(task);

            // Send notification if assignee changed
            //if (!string.IsNullOrEmpty(vm.AssignedToId) && vm.AssignedToId != previousAssignee)
            //    await _taskService.AssignTaskAsync(task.Id, vm.AssignedToId);


            if (!string.IsNullOrEmpty(vm.AssignedToId) && vm.AssignedToId != previousAssignee)
            {
                await _hubContext.Clients
                    .Group(vm.AssignedToId)
                    .SendAsync("ReceiveNotification", new
                    {
                        message = $"You have been assigned the task: {task.Title}",
                        link = Url.Action("Kanban", "Task", new { projectId = vm.ProjectId })
                    });
            }
            return RedirectToAction(nameof(Kanban), new { projectId = vm.ProjectId });
        }

        // ─────────────────────────────────────────
        // POST: /Task/Delete
        // ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int projectId)
        {
            await _taskService.DeleteTaskAsync(id);
            return RedirectToAction(nameof(Kanban), new { projectId });
        }

        // ─────────────────────────────────────────
        // POST: /Task/UpdateStatus  (AJAX - Drag & Drop)
        // ─────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusRequest request)
        {
            if (request is null) return BadRequest();

            await _taskService.UpdateTaskStatusAsync(request.TaskId, request.NewStatus);

            // ── Phase 8: uncomment when ProjectHub is ready ──────────────
            // var task = await _taskService.GetTaskDetailsAsync(request.TaskId);
            // if (task is not null)
            //     await _hubContext.Clients
            //         .Group($"project-{task.ProjectId}")
            //         .SendAsync("TaskStatusChanged", task.Id, request.NewStatus.ToString());
            // ─────────────────────────────────────────────────────────────

            return Ok(new { success = true });
        }
    }

    // ── Small model for the AJAX request body ──
    public class UpdateStatusRequest
    {
        public int TaskId { get; set; }
        public ProjectTaskStatus NewStatus { get; set; }
    }
}
