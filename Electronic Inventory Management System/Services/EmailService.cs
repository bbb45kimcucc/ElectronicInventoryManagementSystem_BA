using MailKit.Net.Smtp; // Giữ lại cái này
using Microsoft.Extensions.Configuration;
using MimeKit;
// XÓA DÒNG: using System.Net.Mail;  <-- Phải xóa dòng này!

namespace ElectronicInventoryManagementSystem.Services // Đảm bảo namespace này khớp với project
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config) { _config = config; }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            var emailSettings = _config.GetSection("EmailSettings");
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(emailSettings["SenderName"], emailSettings["SenderEmail"]));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;
            email.Body = new TextPart("html") { Text = message };

            // Sử dụng MailKit.Net.Smtp.SmtpClient
            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            await smtp.ConnectAsync(emailSettings["Host"], int.Parse(emailSettings["Port"]), MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(emailSettings["Username"], emailSettings["Password"]);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}