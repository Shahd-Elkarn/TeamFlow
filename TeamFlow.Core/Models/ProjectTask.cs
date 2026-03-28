using TeamFlow.Core.Enums;
// alias to avoid conflict with System.Threading.Tasks.TaskStatus
using TaskStatus = TeamFlow.Core.Enums.ProjectTaskStatus;

namespace TeamFlow.Core.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ProjectTaskStatus Status { get; set; } = TaskStatus.ToDo;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public int ProjectId { get; set; }
        public string CreatedById { get; set; } = string.Empty;
        public string? AssignedToId { get; set; }

        // Navigation Properties
        public Project Project { get; set; } = null!;
        public ApplicationUser CreatedBy { get; set; } = null!;
        public ApplicationUser? AssignedTo { get; set; }
    }
}
