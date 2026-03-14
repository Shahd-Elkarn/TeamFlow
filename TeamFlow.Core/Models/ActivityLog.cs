namespace TeamFlow.Core.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;      // "moved task", "added member"
        public string EntityType { get; set; } = string.Empty;  // "Task", "Project"
        public int? EntityId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public string UserId { get; set; } = string.Empty;
        public int? ProjectId { get; set; }

        // Navigation Properties
        public ApplicationUser User { get; set; } = null!;
        public Project? Project { get; set; }
    }
}
