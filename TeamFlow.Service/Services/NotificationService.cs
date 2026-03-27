using TeamFlow.Core.Interfaces;
using TeamFlow.Core.Models;


namespace TeamFlow.Service.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notifRepo;

        public NotificationService(INotificationRepository notifRepo)
            => _notifRepo = notifRepo;

        public Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId)
            => _notifRepo.GetUserNotificationsAsync(userId);

        public Task<int> GetUnreadCountAsync(string userId)
            => _notifRepo.GetUnreadCountAsync(userId);


        public async Task CreateNotificationAsync(Notification notification)
        {
            notification.CreatedAt = DateTime.UtcNow;
            notification.IsRead = false;
            await _notifRepo.AddAsync(notification);
            await _notifRepo.SaveChangesAsync();
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var n = await _notifRepo.GetByIdAsync(notificationId);
            if (n is null) return;
            n.IsRead = true;
            _notifRepo.Update(n);
            await _notifRepo.SaveChangesAsync();
        }

        public Task MarkAllAsReadAsync(string userId)
            => _notifRepo.MarkAllAsReadAsync(userId);

    }
}
