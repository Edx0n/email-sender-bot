namespace EmailSenderBot.Models;

public sealed record EmailSendResult(
    int SentCount,
    int FailedCount,
    IReadOnlyList<string> FailedRecipients);
