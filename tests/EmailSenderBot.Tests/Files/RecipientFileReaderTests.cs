using FluentAssertions;
using EmailSenderBot.Files;

namespace EmailSenderBot.Tests.Files;

public class RecipientFileReaderTests
{
    [Fact]
    public void ReadRecipients_returns_trimmed_addresses_and_ignores_blank_lines()
    {
        var path = Path.GetTempFileName();
        File.WriteAllText(path, " first@example.com \n\nsecond@example.com\r\n   \n");

        var reader = new RecipientFileReader();

        var recipients = reader.ReadRecipients(path);

        recipients.Should().Equal("first@example.com", "second@example.com");
    }

    [Fact]
    public void ReadRecipients_throws_with_the_invalid_line_number()
    {
        var path = Path.GetTempFileName();
        File.WriteAllText(path, "first@example.com\ninvalid-email");

        var reader = new RecipientFileReader();

        var action = () => reader.ReadRecipients(path);

        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*line 2*");
    }

    [Fact]
    public void ReadRecipients_throws_when_no_recipients_are_found()
    {
        var path = Path.GetTempFileName();
        File.WriteAllText(path, " \n\r\n  ");

        var reader = new RecipientFileReader();

        var action = () => reader.ReadRecipients(path);

        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*No recipients*");
    }

    [Fact]
    public void ReadRecipients_throws_a_clear_error_when_the_file_is_missing()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.txt");
        var reader = new RecipientFileReader();

        var action = () => reader.ReadRecipients(path);

        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*recipients file*");
    }
}
