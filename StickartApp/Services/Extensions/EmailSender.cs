using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using StickartApp.Data;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging; // ← أضف هذا

namespace StickartApp.Services.Extensions
{
    public class EmailSender : IEmailSender<ApplicationUser>
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailSender> _logger; // ← أضف هذا

        // ← عدّل الكونستركتور ليحقن الـ logger
        public EmailSender(IConfiguration config, ILogger<EmailSender> logger)
        {
            _config = config;
            _logger = logger;
        }

        public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink)
        {
            string subject = "Confirm your email";
            string body = $"<p>Please confirm your account by <a href='{confirmationLink}'>clicking here</a>.</p>";
            return SendEmailAsync(email, subject, body);
        }

        public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink)
        {
            string subject = "Reset your password";
            string body = $"<p>You can reset your password by <a href='{resetLink}'>clicking here</a>.</p>";
            return SendEmailAsync(email, subject, body);
        }

        public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode)
        {
            string subject = "Your password reset code";
            string body = $"<p>Your password reset code is: <strong>{resetCode}</strong></p>";
            return SendEmailAsync(email, subject, body);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            try
            {
                var host = _config["Email:Host"];
                var port = int.Parse(_config["Email:Port"]);
                var username = _config["Email:Username"];
                var password = _config["Email:Password"];

                using var client = new SmtpClient(host)
                {
                    Port = port,
                    Credentials = new NetworkCredential(username, password),
                    EnableSsl = true
                };

                using var mail = new MailMessage
                {
                    From = new MailAddress(username),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };
                mail.To.Add(toEmail);

                await client.SendMailAsync(mail);
                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}. SMTP: {Host}:{Port}",
                    toEmail, _config["Email:Host"], _config["Email:Port"]);
                throw; // أو يمكنك إرجاع خطأ بدل الرمي إذا أردت
            }
        }
    }
}