using System.Net;
using System.Net.Mail;

namespace AuthServiceProject.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _configuration;

    public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            _logger.LogInformation("In {className}.{methodName} for sending confirmation link to the user",
                nameof(EmailService), nameof(SendEmailAsync));

            string? emailAddress = _configuration["emailAddress"];
            string? appPassword = _configuration["appPassword"];

            if (string.IsNullOrEmpty(emailAddress) || string.IsNullOrEmpty(appPassword))
            {
                throw new InvalidOperationException("Email configuration is missing");
            }

            using var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(emailAddress, appPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailAddress),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
            
            _logger.LogInformation("Email sent successfully to {toEmail}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {toEmail}", toEmail);
            throw; 
        }
    }
}