
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace RestaurantOperations.Services;

public class EmailService(
    IConfiguration configuration,
    ILogger<EmailService> logger) : IEmailService
{
    public async Task SendAsync(string recipient, string subject, string body)
    {
        var host = configuration["EmailSettings:SmtpServer"];
        var from = configuration["EmailSettings:SenderEmail"];
        var senderName = configuration["EmailSettings:SenderName"] ?? "Restaurant OS";
        var username = configuration["EmailSettings:SenderEmail"];
        var password = configuration["EmailSettings:Password"];

        var port = int.TryParse(configuration["EmailSettings:Port"], out var p)
            ? p
            : 465;

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(from) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "Email is not configured. OTP email to {Recipient}",
                recipient);

            return;
        }

        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(senderName, from));
        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;
        message.Body = new TextPart("plain")
        {
            Text = body
        };

        using var client = new SmtpClient();

        try
        {
            logger.LogInformation(
                "Connecting to Gmail SMTP: {Host}:{Port}",
                host, port);

            await client.ConnectAsync(
                host,
                port,
                SecureSocketOptions.SslOnConnect);

            logger.LogInformation(
                "Authenticating using LOGIN with App Password...");

            var mechanism = new SaslMechanismLogin(username, password);

            await client.AuthenticateAsync(mechanism);

            logger.LogInformation(
                "SMTP authenticated. Sending email...");

            await client.SendAsync(new SendRequest(message));

            logger.LogInformation(
                "Email successfully sent to {Recipient}",
                recipient);

            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "MailKit email delivery failed.");
            throw;
        }
    }
}
