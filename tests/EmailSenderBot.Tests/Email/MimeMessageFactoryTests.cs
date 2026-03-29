using FluentAssertions;
using EmailSenderBot.Email;

namespace EmailSenderBot.Tests.Email;

public class MimeMessageFactoryTests
{
    [Fact]
    public void Create_builds_a_message_with_from_to_subject_and_body()
    {
        var factory = new MimeMessageFactory();

        var message = factory.Create("sender@example.com", "to@example.com", "Hello", "Body");

        message.From.Single().ToString().Should().Contain("sender@example.com");
        message.To.Single().ToString().Should().Contain("to@example.com");
        message.Subject.Should().Be("Hello");
        message.TextBody.Should().Be("Body");
    }
}
