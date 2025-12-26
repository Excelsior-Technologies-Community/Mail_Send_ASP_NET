using System.Net;
using System.Net.Mail;

namespace Mail_Send_ASP_NET.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var settings = _config.GetSection("EmailSettings");

            var mail = new MailMessage
            {
                From = new MailAddress(
                    settings["SenderEmail"],
                    settings["SenderName"]
                ),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);

            var smtp = new SmtpClient(settings["SmtpServer"])
            {
                Port = int.Parse(settings["Port"]),
                Credentials = new NetworkCredential(
                    settings["Username"],
                    settings["Password"]
                ),
                EnableSsl = true
            };

            await smtp.SendMailAsync(mail);
        }
    }
}
