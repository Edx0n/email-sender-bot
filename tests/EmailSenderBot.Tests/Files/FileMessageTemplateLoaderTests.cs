using FluentAssertions;
using EmailSenderBot.Files;

namespace EmailSenderBot.Tests.Files;

public class FileMessageTemplateLoaderTests
{
    [Fact]
    public void Load_returns_subject_and_body_from_files()
    {
        var subjectPath = Path.GetTempFileName();
        var bodyPath = Path.GetTempFileName();

        File.WriteAllText(subjectPath, "Hello");
        File.WriteAllText(bodyPath, "Test body");

        var loader = new FileMessageTemplateLoader();

        var template = loader.Load(subjectPath, bodyPath);

        template.Subject.Should().Be("Hello");
        template.Body.Should().Be("Test body");
    }

    [Fact]
    public void Load_throws_when_subject_is_empty()
    {
        var subjectPath = Path.GetTempFileName();
        var bodyPath = Path.GetTempFileName();

        File.WriteAllText(subjectPath, "   ");
        File.WriteAllText(bodyPath, "Test body");

        var loader = new FileMessageTemplateLoader();

        var action = () => loader.Load(subjectPath, bodyPath);

        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*subject*");
    }

    [Fact]
    public void Load_throws_when_body_is_empty()
    {
        var subjectPath = Path.GetTempFileName();
        var bodyPath = Path.GetTempFileName();

        File.WriteAllText(subjectPath, "Hello");
        File.WriteAllText(bodyPath, "   ");

        var loader = new FileMessageTemplateLoader();

        var action = () => loader.Load(subjectPath, bodyPath);

        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*body*");
    }

    [Fact]
    public void Load_throws_a_clear_error_when_the_subject_file_is_missing()
    {
        var subjectPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.txt");
        var bodyPath = Path.GetTempFileName();

        File.WriteAllText(bodyPath, "Test body");

        var loader = new FileMessageTemplateLoader();

        var action = () => loader.Load(subjectPath, bodyPath);

        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*subject file*");
    }

    [Fact]
    public void Load_throws_a_clear_error_when_the_body_file_is_missing()
    {
        var subjectPath = Path.GetTempFileName();
        var bodyPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.txt");

        File.WriteAllText(subjectPath, "Hello");

        var loader = new FileMessageTemplateLoader();

        var action = () => loader.Load(subjectPath, bodyPath);

        action.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*body file*");
    }
}
