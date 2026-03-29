namespace EmailSenderBot.Configuration;

public sealed class GmailSmtpOptions
{
    public required string Email { get; init; }

    public required string AppPassword { get; init; }

    public string Host { get; init; } = "smtp.gmail.com";

    public int Port { get; init; } = 587;
}
