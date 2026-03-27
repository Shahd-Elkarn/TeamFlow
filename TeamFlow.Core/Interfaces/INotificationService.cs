using System;
using System.Collections.Generic;
using System.Text;
using TeamFlow.Core.Models;

namespace TeamFlow.Core.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId);    
        Task<int> GetUnreadCountAsync(string userId);                            
        Task MarkAsReadAsync(int notificationId);         
        Task MarkAllAsReadAsync(string userId);
        Task CreateNotificationAsync(Notification notification);

    }
}
