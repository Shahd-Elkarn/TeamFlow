using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TeamFlow.Core.Enums;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.MVC.Models;
using TeamFlow.MVC.ViewModels.Home;

// alias matches the one used in ProjectTask model
using TaskStatus = TeamFlow.Core.Enums.ProjectTaskStatus;

namespace TeamFlow.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly ITaskService _taskService;
        private readonly INotificationService _notificationService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            IProjectService projectService,
            ITaskService taskService,
            INotificationService notificationService,
            UserManager<ApplicationUser> userManager)
        {
            _projectService = projectService;
            _taskService = taskService;
            _notificationService = notificationService;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────────
        // GET: /Home/Index  →  Dashboard
        // ─────────────────────────────────────────────
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // Update LastSeen
            currentUser.LastSeen = DateTime.UtcNow;
            await _userManager.UpdateAsync(currentUser);

            // ── 1. Projects ───────────────────────────
            var projects = (await _projectService.GetUserProjectsAsync(currentUser.Id)).ToList();

            int totalProjects = projects.Count;
            int newProjectsThisWeek = projects.Count(p =>
                p.CreatedAt >= DateTime.UtcNow.AddDays(-7));

            // ── 2. Tasks via ITaskService ─────────────
            var allTasks = (await _taskService.GetUserTasksAsync(currentUser.Id)).ToList();

            int todoCount = allTasks.Count(t => t.Status == TaskStatus.ToDo);
            int inProgressCount = allTasks.Count(t => t.Status == TaskStatus.InProgress);
            int doneCount = allTasks.Count(t => t.Status == TaskStatus.Done);
            int activeTasks = todoCount + inProgressCount;
            int totalTasks = allTasks.Count;

            double completionRate = totalTasks > 0
                ? Math.Round((double)doneCount / totalTasks * 100, 1)
                : 0;

            int focusPct = activeTasks > 0
                ? (int)Math.Round((double)inProgressCount / activeTasks * 100)
                : 0;

            // ── 3. Bar chart heights (max bar = 90%) ──
            int maxBar = Math.Max(1, Math.Max(todoCount, Math.Max(inProgressCount, doneCount)));
            int todoH = (int)Math.Round((double)todoCount / maxBar * 90);
            int inProgressH = (int)Math.Round((double)inProgressCount / maxBar * 90);
            int doneH = (int)Math.Round((double)doneCount / maxBar * 90);

            // ── 4. Team Members ───────────────────────
            int teamMembers = projects
                .SelectMany(p => p.Members ?? Enumerable.Empty<ProjectMember>())
                .Select(m => m.UserId)
                .Distinct()
                .Count();

            // ── 5. Upcoming Tasks (next 5, not Done) ──
            // ProjectTask has a single AssignedTo (ApplicationUser?) — not a list
            var upcomingTasks = allTasks
                .Where(t => t.Status != TaskStatus.Done)
                .OrderBy(t => t.DueDate.HasValue ? 0 : 1)
                .ThenBy(t => t.DueDate)
                .Take(5)
                .Select(t =>
                {
                    // Build initials from AssignedTo (single user)
                    string? initials = null;
                    string? name = null;

                    if (t.AssignedTo != null)
                    {
                        var fullName = t.AssignedTo.FullName ?? t.AssignedTo.UserName ?? "?";
                        initials = string.Concat(
                            fullName
                                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                .Take(2)
                                .Select(w => w[0].ToString().ToUpper()));
                        name = fullName;
                    }

                    return new UpcomingTaskRow
                    {
                        TaskId = t.Id,
                        Title = t.Title,
                        ProjectName = projects
                            .FirstOrDefault(p => p.Id == t.ProjectId)?.Name ?? "Unknown",
                        DueDate = t.DueDate,
                        Priority = t.Priority.ToString(),
                        AssigneeInitials = initials,
                        AssigneeName = name
                    };
                })
                .ToList();

            // ── 6. Recent Activity (notifications) ────
            var notifications = await _notificationService
                .GetUserNotificationsAsync(currentUser.Id);

            var recentActivity = notifications
                .OrderByDescending(n => n.CreatedAt)
                .Take(5)
                .Select(n => new ActivityRow
                {
                    Message = n.Message,
                    Icon = n.IsRead ? "notifications" : "notifications_active",
                    IconColor = n.IsRead ? "text-outline" : "text-primary",
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToList();

            // ── Build ViewModel ────────────────────────
            var vm = new DashboardViewModel
            {
                CurrentUserName = currentUser.FullName ?? currentUser.UserName ?? "User",
                TotalProjects = totalProjects,
                NewProjectsThisWeek = newProjectsThisWeek,
                ActiveTasks = activeTasks,
                TeamMembers = teamMembers,
                CompletionRate = completionRate,
                FocusPercentage = focusPct,
                TodoTasksCount = todoCount,
                InProgressTasksCount = inProgressCount,
                DoneTasksCount = doneCount,
                TodoBarHeight = Math.Max(todoH, 5),
                InProgressBarHeight = Math.Max(inProgressH, 5),
                DoneBarHeight = Math.Max(doneH, 5),
                UpcomingTasks = upcomingTasks,
                RecentActivity = recentActivity
            };

            return View(vm);
        }

        // ─────────────────────────────────────────────
        // GET: /Home/Privacy
        // ─────────────────────────────────────────────
        public IActionResult Privacy() => View();

        // ─────────────────────────────────────────────
        // GET: /Home/Error
        // ─────────────────────────────────────────────
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}