using MailKit.Net.Smtp;
using MimeKit;

namespace CoffeeWebBackend.Services;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var fromAddress = _config["EmailSettings:From"];
        var smtpHost = _config["EmailSettings:SmtpHost"];
        var smtpPortStr = _config["EmailSettings:SmtpPort"];
        var username = _config["EmailSettings:Username"];
        var password = _config["EmailSettings:Password"];

        if (string.IsNullOrWhiteSpace(fromAddress) ||
            string.IsNullOrWhiteSpace(smtpHost) ||
            string.IsNullOrWhiteSpace(smtpPortStr) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new Exception("Email configuration is missing or invalid.");
        }

        var email = new MimeMessage();
        email.From.Add(new MailboxAddress("Coffee Shop", fromAddress));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;
        email.Body = new TextPart("html") { Text = body };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(smtpHost, int.Parse(smtpPortStr), MailKit.Security.SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(username, password);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
}