using FluentAssertions;
using EmailSenderBot.Application;
using EmailSenderBot.Models;

namespace EmailSenderBot.Tests.Application;

public class ConsoleSummaryFormatterTests
{
    [Fact]
    public void Format_returns_a_readable_summary()
    {
        var formatter = new ConsoleSummaryFormatter();
        var result = new EmailSendResult(2, 1, ["bad@example.com"]);

        var summary = formatter.Format(result);

        summary.Should().Contain("2 sent");
        summary.Should().Contain("1 failed");
        summary.Should().Contain("bad@example.com");
    }
}
