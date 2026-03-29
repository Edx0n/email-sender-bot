using FluentAssertions;
using EmailSenderBot.Configuration;

namespace EmailSenderBot.Tests.Configuration;

public class GmailSmtpOptionsReaderTests
{
    [Fact]
    public void Read_returns_options_from_environment_variables()
    {
        var previousEmail = Environment.GetEnvironmentVariable("GMAIL_EMAIL");
        var previousPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");

        try
        {
            Environment.SetEnvironmentVariable("GMAIL_EMAIL", "sender@example.com");
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", "secret");

            var reader = new GmailSmtpOptionsReader();

            var options = reader.Read();

            options.Email.Should().Be("sender@example.com");
            options.AppPassword.Should().Be("secret");
            options.Host.Should().Be("smtp.gmail.com");
            options.Port.Should().Be(587);
        }
        finally
        {
            Environment.SetEnvironmentVariable("GMAIL_EMAIL", previousEmail);
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", previousPassword);
        }
    }

    [Fact]
    public void Read_throws_when_the_email_variable_is_missing()
    {
        var previousEmail = Environment.GetEnvironmentVariable("GMAIL_EMAIL");
        var previousPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");

        try
        {
            Environment.SetEnvironmentVariable("GMAIL_EMAIL", null);
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", "secret");

            var reader = new GmailSmtpOptionsReader();

            var action = () => reader.Read();

            action.Should()
                .Throw<InvalidOperationException>()
                .WithMessage("*GMAIL_EMAIL*");
        }
        finally
        {
            Environment.SetEnvironmentVariable("GMAIL_EMAIL", previousEmail);
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", previousPassword);
        }
    }

    [Fact]
    public void Read_throws_when_the_app_password_variable_is_missing()
    {
        var previousEmail = Environment.GetEnvironmentVariable("GMAIL_EMAIL");
        var previousPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");

        try
        {
            Environment.SetEnvironmentVariable("GMAIL_EMAIL", "sender@example.com");
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", null);

            var reader = new GmailSmtpOptionsReader();

            var action = () => reader.Read();

            action.Should()
                .Throw<InvalidOperationException>()
                .WithMessage("*GMAIL_APP_PASSWORD*");
        }
        finally
        {
            Environment.SetEnvironmentVariable("GMAIL_EMAIL", previousEmail);
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", previousPassword);
        }
    }
}
