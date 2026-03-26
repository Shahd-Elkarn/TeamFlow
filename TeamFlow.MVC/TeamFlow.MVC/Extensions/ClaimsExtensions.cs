using System.Security.Claims;

namespace TeamFlow.MVC.Extensions
{
    public static class ClaimsExtensions
    {
        public static string GetFullName(this ClaimsPrincipal user)
            => user.FindFirstValue("FullName") ?? user.Identity?.Name ?? "User";

        public static string GetAvatarUrl(this ClaimsPrincipal user)
            => user.FindFirstValue("AvatarUrl") ?? "/images/default-avatar.svg";
    }
}