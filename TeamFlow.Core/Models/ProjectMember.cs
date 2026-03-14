using TeamFlow.Core.Enums;

namespace TeamFlow.Core.Models
{
    public class ProjectMember
    {
        public int Id { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public MemberRole Role { get; set; } = MemberRole.Member;

        // Foreign Keys
        public int ProjectId { get; set; }
        public string UserId { get; set; } = string.Empty;

        // Navigation Properties
        public Project Project { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}
