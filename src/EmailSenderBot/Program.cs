using EmailSenderBot.Application;
using EmailSenderBot.Configuration;
using EmailSenderBot.Email;
using EmailSenderBot.Files;

var rootPath = Directory.GetCurrentDirectory();
var recipientsPath = Path.Combine(rootPath, "recipients.txt");
var subjectPath = Path.Combine(rootPath, "subject.txt");
var bodyPath = Path.Combine(rootPath, "body.txt");

try
{
    var options = new GmailSmtpOptionsReader().Read();
    await using var emailSender = new GmailSmtpEmailSender(options, new MimeMessageFactory());
    var dispatchService = new EmailDispatchService(emailSender);
    var application = new EmailSenderApplication(
        options,
        new RecipientFileReader(),
        new FileMessageTemplateLoader(),
        dispatchService,
        new ConsoleSummaryFormatter());

    var summary = await application.RunAsync(recipientsPath, subjectPath, bodyPath, CancellationToken.None);
    Console.WriteLine(summary);
    return 0;
}
catch (FileNotFoundException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
catch (InvalidOperationException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Unexpected error: {exception.Message}");
    return 1;
}
