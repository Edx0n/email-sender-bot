using FluentAssertions;
using EmailSenderBot.Application;
using EmailSenderBot.Configuration;
using EmailSenderBot.Email;
using EmailSenderBot.Files;

namespace EmailSenderBot.Tests.Application;

public class EmailSenderApplicationTests
{
    [Fact]
    public async Task RunAsync_returns_a_summary_after_sending_all_recipients()
    {
        var tempDirectory = Directory.CreateTempSubdirectory();
        var recipientsPath = Path.Combine(tempDirectory.FullName, "recipients.txt");
        var subjectPath = Path.Combine(tempDirectory.FullName, "subject.txt");
        var bodyPath = Path.Combine(tempDirectory.FullName, "body.txt");

        await File.WriteAllTextAsync(recipientsPath, "first@example.com\nsecond@example.com");
        await File.WriteAllTextAsync(subjectPath, "Hello");
        await File.WriteAllTextAsync(bodyPath, "Body");

        var sender = new FakeEmailSender();
        var dispatchService = new EmailDispatchService(sender);
        var app = new EmailSenderApplication(
            new GmailSmtpOptions
            {
                Email = "sender@example.com",
                AppPassword = "secret"
            },
            new RecipientFileReader(),
            new FileMessageTemplateLoader(),
            dispatchService,
            new ConsoleSummaryFormatter());

        var summary = await app.RunAsync(recipientsPath, subjectPath, bodyPath, CancellationToken.None);

        summary.Should().Contain("2 sent");
        sender.Recipients.Should().Equal("first@example.com", "second@example.com");
    }

    private sealed class FakeEmailSender : IEmailSender
    {
        public List<string> Recipients { get; } = [];

        public Task SendAsync(string from, string to, string subject, string body, CancellationToken cancellationToken)
        {
            Recipients.Add(to);
            return Task.CompletedTask;
        }
    }
}
