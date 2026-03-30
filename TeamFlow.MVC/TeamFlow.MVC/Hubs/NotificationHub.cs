using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace TeamFlow.MVC.Hubs
{
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (userId is not null)
                await Groups.AddToGroupAsync(Context.ConnectionId, userId);

            await base.OnConnectedAsync();
        }

        public async Task JoinProject(int projectId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"project-{projectId}");
        }

        public async Task LeaveProject(int projectId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"project-{projectId}");
        }

        // Called by the server to broadcast a new notification to a user
        public async Task SendNotificationToUser(string userId, string message, string link = "")
        {
            await Clients.Group(userId).SendAsync("ReceiveNotification", new
            {
                message = message,
                link = link,
                timestamp = DateTime.UtcNow.ToString("g")
            });
        }

        // Called by the server to broadcast a task update to all project members
        public async Task BroadcastTaskUpdate(int projectId, int taskId, int newStatus)
        {
            await Clients.Group($"project-{projectId}").SendAsync("TaskStatusChanged", taskId, newStatus);
        }
    }
}