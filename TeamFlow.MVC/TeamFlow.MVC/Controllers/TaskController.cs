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
        private readonly IActivityLogService _activityLogService;
        private readonly INotificationService _notificationService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<NotificationHub> _hubContext;
        public TaskController(ITaskService taskService,
            IProjectService projectService,
            IActivityLogService activityLogService,
            INotificationService notificationService,
            UserManager<ApplicationUser> userManager,
            IHubContext<NotificationHub> hubContext)
        {
            _taskService = taskService;
            _projectService = projectService;
            _activityLogService = activityLogService;
            _notificationService = notificationService;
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

            // Check if user is member of project
            var isMember = await _projectService.IsUserMemberAsync(projectId, userId);
            if (!isMember) return Forbid();

            var allTasks = (await _taskService.GetProjectTasksAsync(projectId)).ToList();
            var userRole = await _projectService.GetUserRoleInProjectAsync(projectId, userId);
            var isProjectManager = await _projectService.IsUserProjectManagerInProjectAsync(projectId, userId);

            // If ProjectManager, show all tasks. If Member, show only assigned tasks
            var tasksToShow = isProjectManager ? allTasks 
                : allTasks.Where(t => t.AssignedToId == userId).ToList();

            var members = await _projectService.GetProjectMembersAsync(projectId);

            var vm = new KanbanViewModel
            {
                ProjectId = projectId,
                ProjectName = project.Name,
                TodoTasks = tasksToShow.Where(t => t.Status == ProjectTaskStatus.ToDo).ToList(),
                InProgressTasks = tasksToShow.Where(t => t.Status == ProjectTaskStatus.InProgress).ToList(),
                InReviewTasks = tasksToShow.Where(t => t.Status == ProjectTaskStatus.InReview).ToList(),
                DoneTasks = tasksToShow.Where(t => t.Status == ProjectTaskStatus.Done).ToList(),
                TeamMembers = members.Select(m => m.User).ToList(),
                UserRole = userRole,
                IsProjectManager = isProjectManager
            };

            return View(vm);
        }

        // ─────────────────────────────────────────
        // GET: /Task/Create?projectId=1
        // ─────────────────────────────────────────
        public async Task<IActionResult> Create(int projectId)
        {
            var userId = _userManager.GetUserId(User)!;

            // Check if user is ProjectManager or Admin in project
            var isAuthorized = await _projectService.IsUserProjectManagerInProjectAsync(projectId, userId);
            if (!isAuthorized) return Forbid();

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

            var userId = _userManager.GetUserId(User)!;

            // Check if user is ProjectManager or Admin in project
            var isAuthorized = await _projectService.IsUserProjectManagerInProjectAsync(vm.ProjectId, userId);
            if (!isAuthorized) return Forbid();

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

            // Validate task
            if (!task.IsValid(out var error))
            {
                ModelState.AddModelError("", error ?? "Invalid task data");
                var members = await _projectService.GetProjectMembersAsync(vm.ProjectId);
                ViewBag.Members = members.Select(m => m.User).ToList();
                return View(vm);
            }

            await _taskService.CreateTaskAsync(task);

            // Log activity
            var currentUser = await _userManager.GetUserAsync(User);
            await _activityLogService.LogActivityAsync(
                currentUserId,
                $"created task: {task.Title}",
                "Task",
                task.Id,
                vm.ProjectId
            );

            if (!string.IsNullOrEmpty(vm.AssignedToId))
            {
                var project = await _projectService.GetProjectByIdAsync(vm.ProjectId);
                var messageText = $"{currentUser!.FullName} assigned task \"{task.Title}\" to you in project \"{project!.Name}\"";
                var notificationLink = Url.Action("Kanban", "Task", new { projectId = vm.ProjectId });

                // Broadcast via SignalR for real-time update
                await _hubContext.Clients
                    .Group(vm.AssignedToId)
                    .SendAsync("ReceiveNotification", new
                    {
                        message = messageText,
                        link = notificationLink,
                        projectName = project!.Name,
                        taskTitle = task.Title,
                        assignedBy = currentUser!.FullName,
                        timestamp = DateTime.UtcNow.ToString("g")
                    });

                // Also send via NotificationReceived event for real-time badge update
                await _hubContext.Clients
                    .Group(vm.AssignedToId)
                    .SendAsync("NotificationReceived", new
                    {
                        message = messageText,
                        link = notificationLink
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

            var userId = _userManager.GetUserId(User)!;
            var userRole = await _projectService.GetUserRoleInProjectAsync(task.ProjectId, userId);

            // Check if user can edit this task
            var canEdit = await _taskService.CanUserEditTaskAsync(id, userId, User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? "Member", userRole ?? MemberRole.Member);
            if (!canEdit) return Forbid();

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
            var task = await _taskService.GetTaskDetailsAsync(vm.Id);
            if (task is null) return NotFound();

            // Validate due date
            var tempTask = new ProjectTask { DueDate = vm.DueDate };
            if (!tempTask.IsValid(out var error))
            {
                ModelState.AddModelError("", error ?? "Invalid task data");
                var members = await _projectService.GetProjectMembersAsync(vm.ProjectId);
                ViewBag.Members = members.Select(m => m.User).ToList();
                return View(vm);
            }

            var userId = _userManager.GetUserId(User)!;
            var userRole = await _projectService.GetUserRoleInProjectAsync(task.ProjectId, userId);

            // Check if user can edit this task
            var canEdit = await _taskService.CanUserEditTaskAsync(vm.Id, userId, User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? "Member", userRole ?? MemberRole.Member);
            if (!canEdit) return Forbid();

            var previousAssignee = task.AssignedToId;

            task.Title = vm.Title;
            task.Description = vm.Description;
            task.Priority = vm.Priority;
            task.Status = vm.Status;
            task.DueDate = vm.DueDate;
            task.AssignedToId = vm.AssignedToId;

            await _taskService.UpdateTaskAsync(task);

            // Log activity
            await _activityLogService.LogActivityAsync(
                userId,
                $"updated task: {task.Title}",
                "Task",
                vm.Id,
                vm.ProjectId
            );

            if (!string.IsNullOrEmpty(vm.AssignedToId) && vm.AssignedToId != previousAssignee)
            {
                var project = await _projectService.GetProjectByIdAsync(vm.ProjectId);
                var messageText = $"You have been assigned the task: {task.Title}";
                var notificationLink = Url.Action("Kanban", "Task", new { projectId = vm.ProjectId });

                // Broadcast via SignalR for real-time update
                await _hubContext.Clients
                    .Group(vm.AssignedToId)
                    .SendAsync("ReceiveNotification", new
                    {
                        message = messageText,
                        link = notificationLink,
                        timestamp = DateTime.UtcNow.ToString("g")
                    });

                // Also send via NotificationReceived event for real-time badge update
                await _hubContext.Clients
                    .Group(vm.AssignedToId)
                    .SendAsync("NotificationReceived", new
                    {
                        message = messageText,
                        link = notificationLink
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
            var task = await _taskService.GetTaskDetailsAsync(id);
            if (task is null) return NotFound();

            var userId = _userManager.GetUserId(User)!;
            var userRole = await _projectService.GetUserRoleInProjectAsync(projectId, userId);

            // Check if user can delete this task
            var canDelete = await _taskService.CanUserDeleteTaskAsync(id, userId, User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? "Member", userRole ?? MemberRole.Member);
            if (!canDelete) return Forbid();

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

            var task = await _taskService.GetTaskDetailsAsync(request.TaskId);
            if (task is null) return NotFound();

            var userId = _userManager.GetUserId(User)!;
            var userRole = await _projectService.GetUserRoleInProjectAsync(task.ProjectId, userId);
            var isProjectManager = await _projectService.IsUserProjectManagerInProjectAsync(task.ProjectId, userId);

            // Member can only update their own assigned tasks
            if (userRole == MemberRole.Member && task.AssignedToId != userId)
                return Forbid();

            var currentUser = await _userManager.GetUserAsync(User);
            var project = await _projectService.GetProjectByIdAsync(task.ProjectId);

            await _taskService.UpdateTaskStatusAsync(request.TaskId, request.NewStatus);

            // Log activity
            await _activityLogService.LogActivityAsync(
                userId,
                $"changed task status to {request.NewStatus}",
                "Task",
                request.TaskId,
                task.ProjectId
            );

            // Broadcast status change to all clients in the project
            await _hubContext.Clients
                .Group($"project-{task.ProjectId}")
                .SendAsync("TaskStatusChanged", task.Id, (int)request.NewStatus);

            // If task is marked as DONE, notify all project members
            if (request.NewStatus == ProjectTaskStatus.Done)
            {
                var projectWithTasks = await _projectService.GetProjectDetailsWithTasksAsync(task.ProjectId);
                var projectTasks = projectWithTasks?.Tasks ?? new List<ProjectTask>();
                var completedTasksCount = projectTasks.Count(t => t.Status == ProjectTaskStatus.Done);
                var totalTasksCount = projectTasks.Count();
                var progressPercentage = totalTasksCount > 0 
                    ? Math.Round((double)completedTasksCount / totalTasksCount * 100) 
                    : 0;

                var notificationMessage = $"Task completed: {task.Title} by {currentUser?.FullName}";

                // Get all project members
                var projectMembers = await _projectService.GetProjectMembersAsync(task.ProjectId);

                // Broadcast task completion to entire project group
                await _hubContext.Clients
                    .Group($"project-{task.ProjectId}")
                    .SendAsync("TaskCompleted", new
                    {
                        taskId = task.Id,
                        taskTitle = task.Title,
                        completedBy = currentUser?.FullName ?? "Unknown",
                        projectId = task.ProjectId,
                        completedTasksCount = completedTasksCount,
                        totalTasksCount = totalTasksCount,
                        progressPercentage = progressPercentage,
                        timestamp = DateTime.UtcNow.ToString("g")
                    });

                // Send notification to all project members
                foreach (var member in projectMembers)
                {
                    if (member.UserId != userId) // Don't notify the person who completed the task
                    {
                        // Save to database
                        await _notificationService.CreateNotificationAsync(new Notification
                        {
                            UserId = member.UserId,
                            Message = notificationMessage,
                            Link = Url.Action("Details", "Projects", new { id = task.ProjectId }),
                            TaskId = task.Id,
                            CreatedAt = DateTime.UtcNow,
                            IsRead = false
                        });

                        // Broadcast real-time notification
                        await _hubContext.Clients
                            .Group(member.UserId)
                            .SendAsync("ReceiveNotification", new
                            {
                                message = notificationMessage,
                                link = Url.Action("Details", "Projects", new { id = task.ProjectId }),
                                timestamp = DateTime.UtcNow.ToString("g")
                            });

                        // Also send via NotificationReceived for badge update
                        await _hubContext.Clients
                            .Group(member.UserId)
                            .SendAsync("NotificationReceived", new
                            {
                                message = notificationMessage,
                                link = Url.Action("Details", "Projects", new { id = task.ProjectId })
                            });
                    }
                }
            }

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
