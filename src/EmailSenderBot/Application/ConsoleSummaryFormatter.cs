using EmailSenderBot.Models;

namespace EmailSenderBot.Application;

public sealed class ConsoleSummaryFormatter
{
    public string Format(EmailSendResult result)
    {
        var summary = $"{result.SentCount} sent, {result.FailedCount} failed";

        if (result.FailedRecipients.Count == 0)
        {
            return summary;
        }

        return $"{summary}{Environment.NewLine}Failed recipients:{Environment.NewLine}- {string.Join($"{Environment.NewLine}- ", result.FailedRecipients)}";
    }
}
