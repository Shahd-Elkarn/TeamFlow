namespace TeamFlow.Core.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string email, string subject, string htmlBody);
        Task<bool> SendInvitationAsync(string email, string inviterName, string role);
        Task<bool> SendNotificationAsync(string email, string title, string message, string? link = null);
    }
}
