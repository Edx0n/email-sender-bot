namespace EmailSenderBot.Models;

public sealed record EmailSendRequest(
    string From,
    IReadOnlyList<string> Recipients,
    string Subject,
    string Body);
