namespace smart_proposals_api.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendHtmlEmailAsync(string to, string subject, string htmlBody, string? plainTextBody = null);
        Task SendWelcomeEmailAsync(string to, string userName, string temporaryPassword);
        Task SendPasswordResetEmailAsync(string to, string userName, string otp);
        Task SendPasswordChangedNotificationAsync(string to, string userName);
        Task SendAccountDeactivatedNotificationAsync(string to, string userName);
    }
}
