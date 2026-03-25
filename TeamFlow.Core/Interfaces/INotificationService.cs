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
        Task CreateNotificationAsync(string userId,
                                            string message,
                                            int? projectId = null,
                                            int? taskId = null);                      
        Task MarkAsReadAsync(int notificationId);         
        Task MarkAllAsReadAsync(string userId);            
    }
}
