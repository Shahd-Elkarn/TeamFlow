using TeamFlow.Core.Enums;
using System.ComponentModel.DataAnnotations;
// alias to avoid conflict with System.Threading.Tasks.TaskStatus
using TaskStatus = TeamFlow.Core.Enums.ProjectTaskStatus;

namespace TeamFlow.Core.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Task title is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Task title must be between 3 and 100 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        public ProjectTaskStatus Status { get; set; } = TaskStatus.ToDo;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        [DataType(DataType.Date)]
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

        // Validation
        public bool IsValid(out string? errorMessage)
        {
            errorMessage = null;

            if (DueDate.HasValue && DueDate.Value < DateTime.UtcNow.Date)
            {
                errorMessage = "Due date cannot be in the past";
                return false;
            }

            return true;
        }
    }
}
