using TeamFlow.Core.Enums;
using TeamFlow.Core.Models;
using TaskStatus = TeamFlow.Core.Enums.ProjectTaskStatus;

namespace TeamFlow.MVC.ViewModels.Project
{
    public class ProjectDetailsViewModel
    {
        //// ── Core project data ──────────────────────────
        public TeamFlow.Core.Models.Project Project { get; set; } = null!;

        //// ── Current logged-in user info ────────────────
        public string CurrentUserId { get; set; } = string.Empty;
        public bool IsCreator { get; set; }
        public MemberRole? UserRole { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsProjectManager { get; set; }

        //// ── Members management ─────────────────────────
        //// Users NOT yet in the project (for Add Member dropdown)
        public List<ApplicationUser> AvailableUsers { get; set; } = new();

        //// ── Computed helpers ───────────────────────────
        public int TotalTasks => Project.Tasks?.Count ?? 0;

        public int CompletedTasks => Project.Tasks?
            .Count(t => t.Status == TaskStatus.Done) ?? 0;

        public int InProgressTasks => Project.Tasks?
            .Count(t => t.Status == TaskStatus.InProgress) ?? 0;

        public int TodoTasks => Project.Tasks?
            .Count(t => t.Status == TaskStatus.ToDo) ?? 0;

        // Progress percentage (0–100)
        public int ProgressPercentage => TotalTasks == 0
            ? 0
            : (int)Math.Round((double)CompletedTasks / TotalTasks * 100);

        // Is the project past its end date?
        public bool IsOverdue => Project.EndDate.Date < DateTime.Today
                                 && Project.Status != ProjectStatus.Completed;

        // Days remaining until end date
        public int DaysRemaining => (int)(Project.EndDate.Date - DateTime.Today).TotalDays;

        // Duration of the project in days
        public int TotalDays => (int)(Project.EndDate.Date - Project.StartDate.Date).TotalDays;

        // Current user's role in the project
        public MemberRole? CurrentUserRole => Project.Members?
            .FirstOrDefault(m => m.UserId == CurrentUserId)?.Role;
    }
}
