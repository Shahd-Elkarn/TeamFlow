namespace TeamFlow.MVC.ViewModels.Home
{
    public class DashboardViewModel
    {
        // ── Stats Cards ────────────────────────────────
        public int TotalProjects { get; set; }
        public int NewProjectsThisWeek { get; set; }
        public int ActiveTasks { get; set; }
        public int TeamMembers { get; set; }
        public double CompletionRate { get; set; }
        public int FocusPercentage { get; set; }

        // ── Bar Chart ──────────────────────────────────
        public int TodoTasksCount { get; set; }
        public int InProgressTasksCount { get; set; }
        public int DoneTasksCount { get; set; }

        // Bar heights as % (5–90), pre-computed in controller
        public int TodoBarHeight { get; set; }
        public int InProgressBarHeight { get; set; }
        public int DoneBarHeight { get; set; }

        // ── Upcoming Tasks ─────────────────────────────
        public List<UpcomingTaskRow> UpcomingTasks { get; set; } = new();

        // ── Recent Activity ────────────────────────────
        public List<ActivityRow> RecentActivity { get; set; } = new();

        // ── Current User ───────────────────────────────
        public string CurrentUserName { get; set; } = "User";
    }

    // ─────────────────────────────────────────────────
    public class UpcomingTaskRow
    {
        public int TaskId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public string Priority { get; set; } = "Medium";

        // Single assignee (matches AssignedTo on ProjectTask)
        public string? AssigneeInitials { get; set; }   // e.g. "JD", null if unassigned
        public string? AssigneeName { get; set; }

        // ── Display helpers ────────────────────────────
        public string DueDateLabel => DueDate.HasValue
            ? DueDate.Value.Date == DateTime.Today
                ? $"Due today, {DueDate.Value:h:mm tt}"
            : DueDate.Value.Date == DateTime.Today.AddDays(1)
                ? $"Tomorrow, {DueDate.Value:h:mm tt}"
            : DueDate.Value.ToString("MMM d, yyyy")
            : "No due date";

        public bool IsOverdue => DueDate.HasValue && DueDate.Value.Date < DateTime.Today;

        public string PriorityIcon => Priority switch
        {
            "High" => "priority_high",
            "Low" => "architecture",
            _ => "edit_note"
        };

        public string PriorityColors => Priority switch
        {
            "High" => "bg-error-container text-error",
            "Low" => "bg-primary-fixed text-on-primary-fixed-variant",
            _ => "bg-secondary-container text-on-secondary-container"
        };
    }

    // ─────────────────────────────────────────────────
    public class ActivityRow
    {
        public string Message { get; set; } = string.Empty;
        public string Icon { get; set; } = "notifications";
        public string IconColor { get; set; } = "text-primary";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }

        public string TimeLabel => (DateTime.UtcNow - CreatedAt) switch
        {
            var d when d.TotalMinutes < 2 => "Just now",
            var d when d.TotalMinutes < 60 => $"{(int)d.TotalMinutes} minutes ago",
            var d when d.TotalHours < 24 => $"{(int)d.TotalHours} hours ago",
            var d when d.TotalDays < 2 => "Yesterday",
            _ => CreatedAt.ToString("MMM dd, yyyy")
        };
    }
}