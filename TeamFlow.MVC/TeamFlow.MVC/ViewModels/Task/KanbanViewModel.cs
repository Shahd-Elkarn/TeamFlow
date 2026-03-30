using TeamFlow.Core.Enums;
using TeamFlow.Core.Models;

namespace TeamFlow.MVC.ViewModels.Task
{
    public class KanbanViewModel
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;

        public List<ProjectTask> TodoTasks { get; set; } = new();
        public List<ProjectTask> InProgressTasks { get; set; } = new();
        public List<ProjectTask> InReviewTasks { get; set; } = new();
        public List<ProjectTask> DoneTasks { get; set; } = new();

        // Team members for assignment dropdown
        public List<ApplicationUser> TeamMembers { get; set; } = new();
        
        // User role in the project
        public MemberRole? UserRole { get; set; }
        public bool IsProjectManager { get; set; }
    }
}
