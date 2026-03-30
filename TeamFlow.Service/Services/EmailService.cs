using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using TeamFlow.Core.Interfaces;

namespace TeamFlow.Service.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;
        private readonly string _senderEmail;
        private readonly string _senderName;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
            _smtpHost = configuration["EmailSettings:SmtpHost"] ?? "smtp.gmail.com";
            _smtpPort = int.Parse(configuration["EmailSettings:SmtpPort"] ?? "587");
            _smtpUsername = configuration["EmailSettings:SmtpUsername"] ?? string.Empty;
            _smtpPassword = configuration["EmailSettings:SmtpPassword"] ?? string.Empty;
            _senderEmail = configuration["EmailSettings:SenderEmail"] ?? "shahd.m7mdd11@gmail.com";
            _senderName = configuration["EmailSettings:SenderName"] ?? "TeamFlow";
        }

        public async Task<bool> SendEmailAsync(string email, string subject, string htmlBody)
        {
            try
            {
                // Skip sending if credentials not configured (for development)
                if (string.IsNullOrEmpty(_smtpUsername) || string.IsNullOrEmpty(_smtpPassword))
                {
                    System.Diagnostics.Debug.WriteLine($"[EMAIL] Not sending (unconfigured) - To: {email}, Subject: {subject}");
                    return true; // Silently succeed in dev
                }

                using (var client = new SmtpClient(_smtpHost, _smtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(_smtpUsername, _smtpPassword);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(_senderEmail, _senderName),
                        Subject = subject,
                        Body = htmlBody,
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(email);

                    await client.SendMailAsync(mailMessage);
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EMAIL ERROR] Failed to send email to {email}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendInvitationAsync(string email, string inviterName, string role)
        {
            var subject = $"You're invited to join TeamFlow as {role}";
            var htmlBody = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background: linear-gradient(135deg, #004354 0%, #005c72 100%); color: white; padding: 30px; text-align: center; border-radius: 8px; }}
                        .content {{ background: #f8f9fa; padding: 30px; margin-top: 20px; border-radius: 8px; }}
                        .button {{ background: #004354; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; display: inline-block; margin-top: 20px; }}
                        .footer {{ color: #70787d; font-size: 12px; margin-top: 30px; text-align: center; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Welcome to TeamFlow!</h1>
                        </div>
                        <div class='content'>
                            <p>Hi there,</p>
                            <p><strong>{inviterName}</strong> has invited you to join <strong>TeamFlow</strong> as a <strong>{role}</strong>.</p>
                            <p>TeamFlow is a modern project management platform that helps teams collaborate, track tasks, and deliver projects on time.</p>
                            <a href='http://localhost:5052/Account/Register' class='button'>Accept Invitation</a>
                            <p style='margin-top: 20px; color: #70787d; font-size: 14px;'>
                                If you didn't expect this invitation, you can ignore this email.
                            </p>
                        </div>
                        <div class='footer'>
                            <p>&copy; 2026 TeamFlow. All rights reserved.</p>
                        </div>
                    </div>
                </body>
                </html>";

            return await SendEmailAsync(email, subject, htmlBody);
        }

        public async Task<bool> SendNotificationAsync(string email, string title, string message, string? link = null)
        {
            var subject = $"TeamFlow Notification: {title}";
            var actionButton = !string.IsNullOrEmpty(link) 
                ? $"<a href='{link}' class='button'>View Details</a>"
                : "";

            var htmlBody = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background: linear-gradient(135deg, #004354 0%, #005c72 100%); color: white; padding: 20px; text-align: center; border-radius: 8px; }}
                        .content {{ background: #f8f9fa; padding: 20px; margin-top: 20px; border-radius: 8px; }}
                        .title {{ color: #004354; font-size: 18px; font-weight: bold; margin-bottom: 10px; }}
                        .message {{ color: #191c1d; line-height: 1.6; }}
                        .button {{ background: #004354; color: white; padding: 10px 25px; text-decoration: none; border-radius: 6px; display: inline-block; margin-top: 15px; }}
                        .footer {{ color: #70787d; font-size: 12px; margin-top: 20px; text-align: center; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h2>TeamFlow Notification</h2>
                        </div>
                        <div class='content'>
                            <div class='title'>{title}</div>
                            <div class='message'>{message}</div>
                            {actionButton}
                        </div>
                        <div class='footer'>
                            <p>&copy; 2026 TeamFlow. All rights reserved.</p>
                        </div>
                    </div>
                </body>
                </html>";

            return await SendEmailAsync(email, subject, htmlBody);
        }
    }
}
