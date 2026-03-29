using MimeKit;

namespace EmailSenderBot.Email;

public sealed class MimeMessageFactory
{
    public MimeMessage Create(string from, string to, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("plain")
        {
            Text = body
        };

        return message;
    }
}
