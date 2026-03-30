using System.ComponentModel.DataAnnotations;

namespace TeamFlow.MVC.ViewModels
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters")]
        public string? Bio { get; set; }

        [Url(ErrorMessage = "Invalid URL for avatar")]
        public string? AvatarUrl { get; set; }

        [Display(Name = "Avatar File")]
        public IFormFile? AvatarFile { get; set; }

        [StringLength(20, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 20 characters")]
        public string? NewPassword { get; set; }

        [StringLength(20, MinimumLength = 6, ErrorMessage = "Confirm password must be between 6 and 20 characters")]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        public string? ConfirmPassword { get; set; }
    }
}
