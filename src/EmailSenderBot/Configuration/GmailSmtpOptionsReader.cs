namespace EmailSenderBot.Configuration;

public sealed class GmailSmtpOptionsReader
{
    public GmailSmtpOptions Read()
    {
        var email = Environment.GetEnvironmentVariable("GMAIL_EMAIL");
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException("The GMAIL_EMAIL environment variable is required.");
        }

        var appPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");
        if (string.IsNullOrWhiteSpace(appPassword))
        {
            throw new InvalidOperationException("The GMAIL_APP_PASSWORD environment variable is required.");
        }

        return new GmailSmtpOptions
        {
            Email = email,
            AppPassword = appPassword
        };
    }
}
