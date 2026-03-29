using TeamFlow.Core.Models;

namespace TeamFlow.MVC.ViewModels.Team
{
    public class TeamViewModel
    {
        public List<TeamMemberRow> Members { get; set; } = new();
        public int TotalMembers { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages => (int)Math.Ceiling((double)TotalMembers / PageSize);
    }

    public class TeamMemberRow
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string SystemRole { get; set; } = string.Empty; // ASP.NET Identity role
        public int ProjectCount { get; set; }
        public DateTime? LastActive { get; set; }
    }

    public class InviteMemberViewModel
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Email is required.")]
        [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Role { get; set; } = "Member";
    }

    public class ChangeRoleViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string NewRole { get; set; } = string.Empty;
    }
}
