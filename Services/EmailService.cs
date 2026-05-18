using SendGrid;
using SendGrid.Helpers.Mail;
using smart_proposals_api.Templates;

namespace smart_proposals_api.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            // For backwards compatibility, treat as plain text and wrap in HTML template
            var htmlBody = EmailTemplates.GetGenericEmail(subject, body);
            await SendHtmlEmailAsync(to, subject, htmlBody, body);
        }

        public async Task SendHtmlEmailAsync(string to, string subject, string htmlBody, string? plainTextBody = null)
        {
            var sendGridSettings = _configuration.GetSection("SendGrid");
            var apiKey = sendGridSettings["ApiKey"];
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(sendGridSettings["FromEmail"], sendGridSettings["FromName"]);
            var toEmail = new EmailAddress(to);
            
            // Use the provided plain text or extract from HTML if not provided
            var textBody = plainTextBody ?? ExtractTextFromHtml(htmlBody);
            
            var msg = MailHelper.CreateSingleEmail(from, toEmail, subject, textBody, htmlBody);
            await client.SendEmailAsync(msg);
        }

        public async Task SendWelcomeEmailAsync(string to, string userName, string temporaryPassword)
        {
            var subject = "Welcome to Smart Proposals - Your Account is Ready!";
            var htmlBody = EmailTemplates.GetWelcomeEmail(userName, to, temporaryPassword);
            var plainTextBody = $@"Welcome to Smart Proposals!

Hello {userName},

Your account has been successfully created on the Smart Proposals platform.

Login Credentials:
Email: {to}
Temporary Password: {temporaryPassword}

IMPORTANT: This is a temporary password. You must change it immediately after your first login for security purposes.

Getting Started:
1. Visit the Smart Proposals login page
2. Enter your email: {to}
3. Enter your temporary password (shown above)
4. You'll be prompted to create a new, secure password
5. Start creating amazing proposals!

If you encounter any issues, please contact your administrator.

Welcome aboard!

© 2024 WebEngineers Software India LLP. All rights reserved.";

            await SendHtmlEmailAsync(to, subject, htmlBody, plainTextBody);
        }

        public async Task SendPasswordResetEmailAsync(string to, string userName, string otp)
        {
            var subject = "Smart Proposals - Password Reset OTP";
            var htmlBody = EmailTemplates.GetPasswordResetEmail(userName, otp);
            var plainTextBody = $@"Password Reset Request

Hello {userName},

We received a request to reset your password for your Smart Proposals account.

Your OTP Code: {otp}

IMPORTANT: This OTP will expire in 10 minutes for security reasons.

How to Reset Your Password:
1. Go to the password reset page
2. Enter your email address
3. Enter the OTP code: {otp}
4. Create a new, secure password
5. Log in with your new password

If you did not request this password reset, please ignore this email.

© 2024 WebEngineers Software India LLP. All rights reserved.";

            await SendHtmlEmailAsync(to, subject, htmlBody, plainTextBody);
        }

        public async Task SendPasswordChangedNotificationAsync(string to, string userName)
        {
            var subject = "Smart Proposals - Password Changed Successfully";
            var htmlBody = EmailTemplates.GetPasswordChangedNotificationEmail(userName);
            var plainTextBody = $@"Password Changed Successfully

Hello {userName},

This is a confirmation that your password for Smart Proposals has been successfully changed.

SECURITY NOTICE: If you did not make this change, please contact your administrator immediately.

Your account security is important to us. Here are some tips to keep your account secure:
- Use a unique password that you don't use for other accounts
- Never share your login credentials with anyone
- Log out when using shared computers
- Contact support if you notice any suspicious activity

Thank you for using Smart Proposals!

© 2024 WebEngineers Software India LLP. All rights reserved.";

            await SendHtmlEmailAsync(to, subject, htmlBody, plainTextBody);
        }

        public async Task SendAccountDeactivatedNotificationAsync(string to, string userName)
        {
            var subject = "Smart Proposals - Account Deactivated";
            var htmlBody = EmailTemplates.GetAccountDeactivatedEmail(userName);
            var plainTextBody = $@"Account Deactivated

Hello {userName},

Your Smart Proposals account has been deactivated by an administrator.

NOTICE: You will no longer be able to access the Smart Proposals platform with this account.

If you believe this was done in error or if you have questions about this action, please contact your administrator or our support team.

Thank you for using Smart Proposals.

© 2024 WebEngineers Software India LLP. All rights reserved.";

            await SendHtmlEmailAsync(to, subject, htmlBody, plainTextBody);
        }

        private static string ExtractTextFromHtml(string html)
        {
            // Simple HTML to text conversion for fallback
            var text = html
                .Replace("<br>", "\n")
                .Replace("<br/>", "\n")
                .Replace("<br />", "\n")
                .Replace("</p>", "\n")
                .Replace("</div>", "\n")
                .Replace("</h1>", "\n")
                .Replace("</h2>", "\n")
                .Replace("</h3>", "\n");

            // Remove HTML tags
            text = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]*>", "");
            
            // Clean up multiple newlines
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\n\s*\n", "\n\n");
            
            return text.Trim();
        }
    }
}
