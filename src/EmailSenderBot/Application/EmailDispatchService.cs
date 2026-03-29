using EmailSenderBot.Email;
using EmailSenderBot.Models;

namespace EmailSenderBot.Application;

public sealed class EmailDispatchService(IEmailSender emailSender)
{
    public async Task<EmailSendResult> SendToAllAsync(EmailSendRequest request, CancellationToken cancellationToken)
    {
        var sentCount = 0;
        var failedRecipients = new List<string>();

        foreach (var recipient in request.Recipients)
        {
            try
            {
                await emailSender.SendAsync(
                    request.From,
                    recipient,
                    request.Subject,
                    request.Body,
                    cancellationToken);

                sentCount++;
            }
            catch (Exception)
            {
                failedRecipients.Add(recipient);
            }
        }

        return new EmailSendResult(sentCount, failedRecipients.Count, failedRecipients);
    }
}
