using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Task5.Services.EmailConfirmation;

namespace Task5.Services;

public class EmailService
{
    private readonly EmailSettings emailSettings;
    private readonly ILogger<EmailService> logger;

    public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
    {
        this.emailSettings = emailSettings.Value;
        this.logger = logger;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string html,
        string text,
        CancellationToken cancellationToken = default)
    {
        var mimeMessage = new MimeMessage();
        mimeMessage.From.Add(new MailboxAddress(emailSettings.FromName, emailSettings.FromAddress));
        mimeMessage.To.Add(MailboxAddress.Parse(to));
        mimeMessage.Subject = subject;

        mimeMessage.Body = new BodyBuilder { HtmlBody = html, TextBody = text }.ToMessageBody();

        using var smtpClient = new SmtpClient { Timeout = 10_000 };

        var socketOptions = emailSettings.UseStartTls
            ? SecureSocketOptions.StartTls
            : SecureSocketOptions.SslOnConnect;

        await smtpClient.ConnectAsync(emailSettings.Host, emailSettings.Port, socketOptions, cancellationToken);
        await smtpClient.AuthenticateAsync(emailSettings.Username, emailSettings.Password, cancellationToken);
        await smtpClient.SendAsync(mimeMessage, cancellationToken);
        await smtpClient.DisconnectAsync(true, cancellationToken);
    }
}