using TeamFlow.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace TeamFlow.Core.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Project name must be between 3 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public string CreatedById { get; set; } = string.Empty;

        // Navigation Properties
        public ApplicationUser CreatedBy { get; set; } = null!;
        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

        // Validation
        public bool IsValid(out string? errorMessage)
        {
            errorMessage = null;

            if (EndDate <= StartDate)
            {
                errorMessage = "End date must be after start date";
                return false;
            }

            if (StartDate < DateTime.UtcNow.Date)
            {
                errorMessage = "Start date cannot be in the past";
                return false;
            }

            return true;
        }
    }
}
