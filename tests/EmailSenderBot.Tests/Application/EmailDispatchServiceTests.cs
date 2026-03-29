using FluentAssertions;
using EmailSenderBot.Application;
using EmailSenderBot.Email;
using EmailSenderBot.Models;

namespace EmailSenderBot.Tests.Application;

public class EmailDispatchServiceTests
{
    [Fact]
    public async Task SendToAllAsync_records_success_for_each_recipient()
    {
        var sender = new FakeEmailSender();
        var service = new EmailDispatchService(sender);
        var request = new EmailSendRequest(
            "sender@example.com",
            ["first@example.com", "second@example.com"],
            "Hello",
            "World");

        var result = await service.SendToAllAsync(request, CancellationToken.None);

        result.SentCount.Should().Be(2);
        result.FailedCount.Should().Be(0);
        sender.Recipients.Should().Equal("first@example.com", "second@example.com");
    }

    [Fact]
    public async Task SendToAllAsync_records_failures_and_continues_with_next_recipient()
    {
        var sender = new FakeEmailSender("first@example.com");
        var service = new EmailDispatchService(sender);
        var request = new EmailSendRequest(
            "sender@example.com",
            ["first@example.com", "second@example.com"],
            "Hello",
            "World");

        var result = await service.SendToAllAsync(request, CancellationToken.None);

        result.SentCount.Should().Be(1);
        result.FailedCount.Should().Be(1);
        result.FailedRecipients.Should().Equal("first@example.com");
        sender.Recipients.Should().Equal("first@example.com", "second@example.com");
    }

    private sealed class FakeEmailSender : IEmailSender
    {
        private readonly string? failingRecipient;

        public FakeEmailSender(string? failingRecipient = null)
        {
            this.failingRecipient = failingRecipient;
        }

        public List<string> Recipients { get; } = [];

        public Task SendAsync(string from, string to, string subject, string body, CancellationToken cancellationToken)
        {
            Recipients.Add(to);

            if (to == failingRecipient)
            {
                throw new InvalidOperationException("Simulated failure");
            }

            return Task.CompletedTask;
        }
    }
}
