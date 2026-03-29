using EmailSenderBot.Configuration;
using EmailSenderBot.Files;
using EmailSenderBot.Models;

namespace EmailSenderBot.Application;

public sealed class EmailSenderApplication(
    GmailSmtpOptions options,
    RecipientFileReader recipientFileReader,
    FileMessageTemplateLoader templateLoader,
    EmailDispatchService dispatchService,
    ConsoleSummaryFormatter summaryFormatter)
{
    public async Task<string> RunAsync(
        string recipientsPath,
        string subjectPath,
        string bodyPath,
        CancellationToken cancellationToken)
    {
        var recipients = recipientFileReader.ReadRecipients(recipientsPath);
        var template = templateLoader.Load(subjectPath, bodyPath);
        var request = new EmailSendRequest(options.Email, recipients, template.Subject, template.Body);
        var result = await dispatchService.SendToAllAsync(request, cancellationToken);

        return summaryFormatter.Format(result);
    }
}
