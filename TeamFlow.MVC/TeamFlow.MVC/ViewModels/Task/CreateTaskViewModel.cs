using System.ComponentModel.DataAnnotations;
using TeamFlow.Core.Enums;

namespace TeamFlow.MVC.ViewModels.Task
{
    public class CreateTaskViewModel
    {
        [Required(ErrorMessage = "Task title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

        public string? AssignedToId { get; set; }

        [Required]
        public int ProjectId { get; set; }
    }
}
