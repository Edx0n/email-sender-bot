using EmailSenderBot.Configuration;
using EmailSenderBot.Email;
using EmailSenderBot.Files;

namespace EmailSenderBot.Tests.Smoke;

public class ProjectShapeTests
{
    [Fact]
    public void Project_exposes_core_services()
    {
        Assert.NotNull(typeof(GmailSmtpOptions));
        Assert.NotNull(typeof(IEmailSender));
        Assert.NotNull(typeof(RecipientFileReader));
        Assert.NotNull(typeof(FileMessageTemplateLoader));
    }
}
