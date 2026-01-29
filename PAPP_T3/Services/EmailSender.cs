using Microsoft.Extensions.Configuration;

namespace PAPP_T3.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(IConfiguration config, ILogger<EmailSender> logger)
        {
            _config = config;
            _logger = logger;
        }

        public Task SendEmailAsync(string toEmail, string subject, string body)
        {

            var smtpHost = _config["Smtp:Host"];
            if (string.IsNullOrWhiteSpace(smtpHost))
            {
                _logger.LogInformation("Email to: {to} subject: {subject} body: {body}", toEmail, subject, body);
                return Task.CompletedTask;
            }

            _logger.LogInformation("(SMTP configured) Email to: {to} subject: {subject}", toEmail, subject);
            return Task.CompletedTask;
        }
    }
}