using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;
using TeamFlow.MVC.ViewModels.Analytic;
using TaskStatus = TeamFlow.Core.Enums.ProjectTaskStatus;
using TeamFlow.Core.Enums;

namespace TeamFlow.MVC.Controllers
{
    [Authorize(Roles = "Admin,ProjectManager")]
    public class AnalyticsController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly ITaskService _taskService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AnalyticsController(
            IProjectService projectService,
            ITaskService taskService,
            UserManager<ApplicationUser> userManager)
        {
            _projectService = projectService;
            _taskService = taskService;
            _userManager = userManager;
        }

        // GET: /Dashboard
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // ── Fetch data ─────────────────────────────
            var userProjects = await _projectService.GetUserProjectsAsync(currentUser.Id);
            var userTasks = await _taskService.GetUserTasksAsync(currentUser.Id);

            var projectList = userProjects.ToList();
            var taskList = userTasks.ToList();
            
            // Reload recent projects with tasks for the Timeline view
            var recentProjectIds = projectList
                .OrderByDescending(p => p.CreatedAt)
                .Take(4)
                .Select(p => p.Id)
                .ToList();
            
            var recentProjectsWithTasks = new List<Project>();
            foreach (var projectId in recentProjectIds)
            {
                var project = await _projectService.GetProjectDetailsWithTasksAsync(projectId);
                if (project != null)
                    recentProjectsWithTasks.Add(project);
            }

            // ── Task status counts ─────────────────────
            var toDo = taskList.Count(t => t.Status == TaskStatus.ToDo);
            var inProgress = taskList.Count(t => t.Status == TaskStatus.InProgress);
            var inReview = taskList.Count(t => t.Status == TaskStatus.InReview);
            var done = taskList.Count(t => t.Status == TaskStatus.Done);
            var total = taskList.Count;

            // ── On-time rate ───────────────────────────
            // Tasks that were completed (Done) and not overdue
            var completedOnTime = taskList.Count(t =>
                t.Status == TaskStatus.Done &&
                (!t.DueDate.HasValue || t.DueDate.Value.Date >= t.CreatedAt.Date));

            int onTimeRate = done == 0 ? 100
                : (int)Math.Round((double)completedOnTime / done * 100);

            // ── Completed this month ───────────────────
            var now = DateTime.UtcNow;
            var completedThisMonth = taskList.Count(t =>
                t.Status == TaskStatus.Done &&
                t.DueDate.HasValue &&
                t.DueDate.Value.Month == now.Month &&
                t.DueDate.Value.Year == now.Year);

            // ── Project performance table ──────────────
            var performances = projectList.Select(p =>
            {
                var pTasks = p.Tasks?.ToList() ?? new();
                var pTotal = pTasks.Count;
                var pDone = pTasks.Count(t => t.Status == TaskStatus.Done);
                var progress = pTotal == 0 ? 0 : (int)Math.Round((double)pDone / pTotal * 100);
                var isAtRisk = p.EndDate.Date < DateTime.Today.AddDays(7)
                                && p.Status != ProjectStatus.Completed
                                && progress < 80;
                var isCompleted = p.Status == ProjectStatus.Completed;

                // Initials from project name
                var words = p.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var initials = words.Length >= 2
                    ? $"{words[0][0]}{words[1][0]}".ToUpper()
                    : p.Name.Substring(0, Math.Min(2, p.Name.Length)).ToUpper();

                // Next milestone = end date label
                var daysLeft = (p.EndDate.Date - DateTime.Today).TotalDays;
                var milestone = daysLeft < 0
                    ? $"Overdue by {Math.Abs((int)daysLeft)} days"
                    : daysLeft == 0
                        ? "Due Today"
                        : $"Due in {(int)daysLeft} days ({p.EndDate:MMM dd})";

                return new ProjectPerformance
                {
                    Id = p.Id,
                    Name = p.Name,
                    Initials = initials,
                    Progress = progress,
                    IsAtRisk = isAtRisk,
                    IsCompleted = isCompleted,
                    NextMilestone = milestone,
                    EndDate = p.EndDate
                };
            })
            .OrderBy(p => p.EndDate)
            .Take(6)
            .ToList();

            // ── Upcoming tasks (next 5 due, not done) ──
            var upcomingTasks = taskList
                .Where(t => t.Status != TaskStatus.Done && t.DueDate.HasValue)
                .OrderBy(t => t.DueDate)
                .Take(5)
                .ToList();

            // ── Recent projects (last 4 created) ───────
            // Already loaded above with tasks for the Timeline view

            // ── Build ViewModel ────────────────────────
            var vm = new AnalyticsViewModel
            {
                TotalProjects = projectList.Count,
                ActiveTasks = inProgress + toDo,
                OnTimeRate = onTimeRate,
                CompletedThisMonth = completedThisMonth,
                TasksToDo = toDo,
                TasksInProgress = inProgress,
                TasksInReview = inReview,
                TasksDone = done,
                ProjectPerformances = performances,
                UpcomingTasks = upcomingTasks,
                RecentProjects = recentProjectsWithTasks,
                CurrentUserName = currentUser.FullName
            };

            return View(vm);
        }
    }
}
