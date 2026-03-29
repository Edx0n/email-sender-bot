using EmailSenderBot.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace EmailSenderBot.Email;

public sealed class GmailSmtpEmailSender : IEmailSender, IAsyncDisposable
{
    private readonly GmailSmtpOptions options;
    private readonly MimeMessageFactory messageFactory;
    private readonly SmtpClient smtpClient = new();

    public GmailSmtpEmailSender(GmailSmtpOptions options, MimeMessageFactory messageFactory)
    {
        this.options = options;
        this.messageFactory = messageFactory;
    }

    public async Task SendAsync(string from, string to, string subject, string body, CancellationToken cancellationToken)
    {
        if (!smtpClient.IsConnected)
        {
            await smtpClient.ConnectAsync(options.Host, options.Port, SecureSocketOptions.StartTls, cancellationToken);
            await smtpClient.AuthenticateAsync(options.Email, options.AppPassword, cancellationToken);
        }

        var message = messageFactory.Create(from, to, subject, body);
        await smtpClient.SendAsync(message, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (smtpClient.IsConnected)
        {
            await smtpClient.DisconnectAsync(true);
        }

        smtpClient.Dispose();
    }
}
