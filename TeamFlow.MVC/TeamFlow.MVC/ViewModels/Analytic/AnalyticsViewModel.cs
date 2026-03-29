using TeamFlow.Core.Models;
using TaskStatus = TeamFlow.Core.Enums.ProjectTaskStatus;
using TeamFlow.Core.Enums;

namespace TeamFlow.MVC.ViewModels.Analytic
{
    public class AnalyticsViewModel
    {
        // ── Top Metric Cards ───────────────────────────
        public int TotalProjects { get; set; }
        public int ActiveTasks { get; set; }
        public int OnTimeRate { get; set; }   // percentage 0–100
        public int CompletedThisMonth { get; set; }

        // ── Task Status Distribution ───────────────────
        public int TasksToDo { get; set; }
        public int TasksInProgress { get; set; }
        public int TasksInReview { get; set; }
        public int TasksDone { get; set; }
        public int TotalTasks => TasksToDo + TasksInProgress + TasksInReview + TasksDone;

        // ── Project Performance Table ──────────────────
        public List<ProjectPerformance> ProjectPerformances { get; set; } = new();

        // ── Upcoming / Overdue Tasks ───────────────────
        public List<ProjectTask> UpcomingTasks { get; set; } = new();

        // ── Recent Projects ────────────────────────────
        public List<TeamFlow.Core.Models.Project> RecentProjects { get; set; } = new();

        // ── Current User ──────────────────────────────
        public string CurrentUserName { get; set; } = string.Empty;
    }

    public class ProjectPerformance
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public int Progress { get; set; }   // 0–100
        public bool IsAtRisk { get; set; }
        public bool IsCompleted { get; set; }
        public string? NextMilestone { get; set; }  // e.g. due date label
        public DateTime? EndDate { get; set; }

        public string HealthLabel => IsCompleted ? "Completed"
                                   : IsAtRisk ? "At Risk"
                                   : "Stable";

        public string HealthStyle => IsCompleted ? "bg-primary-fixed/30 text-primary"
                                   : IsAtRisk ? "bg-amber-50 text-amber-700"
                                   : "bg-green-50 text-green-700";

        public string HealthDot => IsCompleted ? "bg-primary"
                                   : IsAtRisk ? "bg-amber-500"
                                   : "bg-green-600";

        public string BarColor => IsCompleted ? "bg-primary"
                                   : IsAtRisk ? "bg-amber-400"
                                   : "bg-primary";
    }
}
