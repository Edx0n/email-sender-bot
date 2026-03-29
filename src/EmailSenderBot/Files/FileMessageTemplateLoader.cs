using EmailSenderBot.Models;

namespace EmailSenderBot.Files;

public sealed class FileMessageTemplateLoader
{
    public EmailMessageTemplate Load(string subjectPath, string bodyPath)
    {
        if (!File.Exists(subjectPath))
        {
            throw new InvalidOperationException("The subject file was not found.");
        }

        if (!File.Exists(bodyPath))
        {
            throw new InvalidOperationException("The body file was not found.");
        }

        var subject = File.ReadAllText(subjectPath);
        var body = File.ReadAllText(bodyPath);

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new InvalidOperationException("The subject file is empty.");
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new InvalidOperationException("The body file is empty.");
        }

        return new EmailMessageTemplate(subject, body);
    }
}
