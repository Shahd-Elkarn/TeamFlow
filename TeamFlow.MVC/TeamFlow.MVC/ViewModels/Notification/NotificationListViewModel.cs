using TeamFlow.Core.Models;

namespace TeamFlow.MVC.ViewModels.Notification
{
    public class NotificationListViewModel
    {
        public List<Core.Models.Notification> Notifications { get; set; } = new();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; } = 10;

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
