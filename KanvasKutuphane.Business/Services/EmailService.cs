using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace KanvasKutuphane.Business.Services
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string SmtpUser { get; set; }
        public string SmtpPass { get; set; }
        public string FromAddress { get; set; }
    }

    public interface IEmailService
    {
        bool IsConfigured { get; }
        Task SendAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(_settings.SmtpServer) && !string.IsNullOrWhiteSpace(_settings.FromAddress);

        public async Task SendAsync(string toEmail, string subject, string body)
        {
            using var client = new SmtpClient(_settings.SmtpServer, _settings.SmtpPort)
            {
                EnableSsl = _settings.EnableSsl
            };
            if (!string.IsNullOrEmpty(_settings.SmtpUser))
                client.Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPass);

            using var mail = new MailMessage(
                new MailAddress(_settings.FromAddress, "Kanvas Kütüphane"), new MailAddress(toEmail))
            {
                Subject = subject,
                Body = body
            };
            await client.SendMailAsync(mail);
        }
    }
}
