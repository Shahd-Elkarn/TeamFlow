namespace TeamFlow.Core.Constants
{
    public static class ApplicationConstants
    {
        // Role Constants
        public const string ROLE_ADMIN = "Admin";
        public const string ROLE_PROJECT_MANAGER = "ProjectManager";
        public const string ROLE_MEMBER = "Member";

        // Role array for seeding
        public static readonly string[] AllRoles = 
        { 
            ROLE_ADMIN, 
            ROLE_PROJECT_MANAGER, 
            ROLE_MEMBER 
        };

        // Default values
        public const string DEFAULT_AVATAR_URL = "/images/default-avatar.svg";
        public const long MAX_AVATAR_FILE_SIZE = 2 * 1024 * 1024; // 2MB

        // Pagination
        public const int DEFAULT_PAGE_SIZE = 10;
        public const int MAX_PAGE_SIZE = 100;
    }
}
