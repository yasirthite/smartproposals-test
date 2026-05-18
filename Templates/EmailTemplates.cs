namespace smart_proposals_api.Templates
{
    public static class EmailTemplates
    {
        private const string BaseTemplate = @"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>{TITLE}</title>
    <style>
        body {{
            margin: 0;
            padding: 0;
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, 'Fira Sans', 'Droid Sans', 'Helvetica Neue', sans-serif;
            background-color: #f7f9fc;
            line-height: 1.6;
            color: #334155;
        }}
        .email-container {{
            max-width: 600px;
            margin: 20px auto;
            background-color: #ffffff;
            border-radius: 8px;
            border: 1px solid #e2e8f0;
            overflow: hidden;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
        }}
        .header {{
            background-color: #0f172a; /* Dark Slate Blue */
            padding: 32px;
            text-align: center;
            color: white;
        }}
        .header h1 {{
            margin: 0;
            font-size: 24px;
            font-weight: 600;
        }}
        .content {{
            padding: 32px;
        }}
        .content h2 {{
            color: #0f172a;
            font-size: 22px;
            margin: 0 0 16px 0;
            font-weight: 600;
        }}
        .content p {{
            margin: 0 0 16px 0;
            font-size: 16px;
        }}
        .content ul {{
            margin: 0 0 16px 20px;
            padding: 0;
        }}
        .content li {{
            margin-bottom: 8px;
        }}
        .info-box {{
            background-color: #f1f5f9;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            padding: 20px;
            margin: 24px 0;
        }}
        .info-box h3 {{
            margin: 0 0 12px 0;
            color: #1e293b;
            font-size: 16px;
            font-weight: 600;
        }}
        .credential-item {{
            margin: 8px 0;
            font-size: 14px;
            font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
        }}
        .credential-label {{
            font-weight: 600;
            color: #475569;
            display: inline-block;
            width: 90px;
        }}
        .credential-value {{
            color: #0f172a;
            font-weight: 600;
        }}
        .notice-box {{
            background-color: #fffbeb;
            border-left: 4px solid #f59e0b;
            padding: 16px;
            margin: 24px 0;
        }}
        .notice-box p {{
            margin: 0;
            color: #b45309;
            font-weight: 500;
            font-size: 14px;
        }}
        .button {{
            display: inline-block;
            background-color: #2563eb; /* Vibrant Blue */
            color: white !important;
            text-decoration: none;
            padding: 12px 24px;
            border-radius: 6px;
            font-weight: 600;
            margin: 24px 0;
            text-align: center;
        }}
        .otp-code {{
            background-color: #f1f5f9;
            color: #0f172a;
            font-size: 36px;
            font-weight: bold;
            text-align: center;
            padding: 20px;
            border-radius: 8px;
            margin: 24px 0;
            letter-spacing: 8px;
            font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
        }}
        .footer {{
            background-color: #f8fafc;
            padding: 24px;
            text-align: center;
            border-top: 1px solid #e2e8f0;
        }}
        .footer p {{
            margin: 0;
            font-size: 14px;
            color: #64748b;
        }}
        .footer .copyright {{
            margin-top: 12px;
            font-size: 12px;
            color: #94a3b8;
        }}
        @media only screen and (max-width: 600px) {{
            .content, .header {{
                padding: 24px;
            }}
        }}
    </style>
</head>
<body>
    <div class=""email-container"">
        <div class=""header"">
            <h1>Smart Proposals</h1>
        </div>
        <div class=""content"">
            {CONTENT}
        </div>
        <div class=""footer"">
            <p>Powered by WebEngineers AI</p>
            <p class=""copyright"">© 2024 WebEngineers Software India LLP. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

        public static string GetWelcomeEmail(string userName, string email, string temporaryPassword)
        {
            var content = $@"
                <h2>Welcome to Smart Proposals!</h2>
                <p>Hello <strong>{userName}</strong>,</p>
                <p>Your account has been created on the Smart Proposals platform. Please find your login credentials below.</p>
                
                <div class=""info-box"">
                    <h3>Your Login Credentials</h3>
                    <div class=""credential-item"">
                        <span class=""credential-label"">Email:</span>
                        <span class=""credential-value"">{email}</span>
                    </div>
                    <div class=""credential-item"">
                        <span class=""credential-label"">Password:</span>
                        <span class=""credential-value"">{temporaryPassword}</span>
                    </div>
                </div>

                <div class=""notice-box"">
                    <p><strong>Important:</strong> For your security, you must change this temporary password immediately after your first login.</p>
                </div>

                <p>To get started, please log in with the credentials provided. You will be prompted to set a new password.</p>
                
                <p>If you have any questions, please contact your administrator.</p>
                
                <p>Best regards,<br>The Smart Proposals Team</p>";

            return BaseTemplate
                .Replace("{TITLE}", "Welcome to Smart Proposals")
                .Replace("{CONTENT}", content);
        }

        public static string GetPasswordResetEmail(string userName, string otp)
        {
            var content = $@"
                <h2>Password Reset Request</h2>
                <p>Hello <strong>{userName}</strong>,</p>
                <p>We received a request to reset your password. Use the One-Time Password (OTP) below to proceed. If you did not make this request, you can safely ignore this email.</p>
                
                <div class=""otp-code"">{otp}</div>

                <div class=""notice-box"">
                    <p><strong>Important:</strong> This OTP will expire in 10 minutes.</p>
                </div>

                <p>To complete the password reset, enter this code on the reset password page.</p>
                
                <p>Best regards,<br>The Smart Proposals Team</p>";

            return BaseTemplate
                .Replace("{TITLE}", "Password Reset - Smart Proposals")
                .Replace("{CONTENT}", content);
        }

        public static string GetGenericEmail(string subject, string message)
        {
            var content = $@"
                <h2>{subject}</h2>
                <p>{message.Replace("\n", "<br>")}</p>
                
                <p>Thank you for using Smart Proposals!</p>";

            return BaseTemplate
                .Replace("{TITLE}", subject)
                .Replace("{CONTENT}", content);
        }

        public static string GetPasswordChangedNotificationEmail(string userName)
        {
            var content = $@"
                <h2>Password Changed Successfully</h2>
                <p>Hello <strong>{userName}</strong>,</p>
                <p>This email confirms that the password for your Smart Proposals account has been successfully changed.</p>
                
                <div class=""notice-box"">
                    <p><strong>Security Notice:</strong> If you did not authorize this change, please contact your administrator immediately to secure your account.</p>
                </div>

                <p>Your account security is our priority.</p>
                
                <p>Best regards,<br>The Smart Proposals Team</p>";

            return BaseTemplate
                .Replace("{TITLE}", "Password Changed - Smart Proposals")
                .Replace("{CONTENT}", content);
        }

        public static string GetAccountDeactivatedEmail(string userName)
        {
            var content = $@"
                <h2>Account Deactivated</h2>
                <p>Hello <strong>{userName}</strong>,</p>
                <p>This email is to inform you that your Smart Proposals account has been deactivated by an administrator.</p>
                
                <div class=""notice-box"">
                    <p>You will no longer be able to access the Smart Proposals platform with this account.</p>
                </div>

                <p>If you believe this was done in error or have any questions, please contact your system administrator.</p>
                
                <p>Best regards,<br>The Smart Proposals Team</p>";

            return BaseTemplate
                .Replace("{TITLE}", "Account Deactivated - Smart Proposals")
                .Replace("{CONTENT}", content);
        }
    }
}