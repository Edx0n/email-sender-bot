# Gmail Email Sender Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Build a reusable C# console app that sends one email message to many recipients using Gmail SMTP with an App Password and file-based inputs.

**Architecture:** Create a small console application with isolated services for configuration, file loading, recipient parsing, orchestration, and SMTP delivery. Keep SMTP transport behind an interface so the application flow can be tested without hitting Gmail in automated tests.

**Tech Stack:** .NET 10 SDK, C#, xUnit, FluentAssertions, MailKit

---

### Task 1: Prepare the local .NET workspace

**Files:**
- Create: `src/`
- Create: `tests/`
- Create: `README.md`

**Step 1: Verify .NET is available**

Run: `dotnet --info`
Expected: SDK details are shown.

**Step 2: Install the .NET 10 SDK if missing**

Run on Windows: `winget install Microsoft.DotNet.SDK.10`
Expected: The .NET 10 SDK installs successfully.

**Step 3: Re-run the SDK verification**

Run: `dotnet --info`
Expected: Output includes a .NET 10 SDK entry.

**Step 4: Create the solution and projects**

Run:

```powershell
dotnet new sln -n EmailSenderBot
dotnet new console -n EmailSenderBot -o src/EmailSenderBot
dotnet new xunit -n EmailSenderBot.Tests -o tests/EmailSenderBot.Tests
dotnet sln add src/EmailSenderBot/EmailSenderBot.csproj
dotnet sln add tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj
dotnet add tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj reference src/EmailSenderBot/EmailSenderBot.csproj
```

Expected: Solution and both projects are created and linked.

**Step 5: Commit**

```bash
git add .
git commit -m "chore: scaffold email sender solution"
```

### Task 2: Add dependencies and create the initial project layout

**Files:**
- Modify: `src/EmailSenderBot/EmailSenderBot.csproj`
- Modify: `tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj`
- Create: `src/EmailSenderBot/Configuration/`
- Create: `src/EmailSenderBot/Email/`
- Create: `src/EmailSenderBot/Files/`
- Create: `src/EmailSenderBot/Models/`

**Step 1: Add the failing dependency expectations**

Write a basic test file placeholder that references planned namespaces and types so the build fails for missing types.

File: `tests/EmailSenderBot.Tests/Smoke/ProjectShapeTests.cs`

```csharp
using EmailSenderBot.Configuration;
using EmailSenderBot.Email;
using EmailSenderBot.Files;

namespace EmailSenderBot.Tests.Smoke;

public class ProjectShapeTests
{
    [Fact]
    public void Project_exposes_core_services()
    {
        typeof(GmailSmtpOptions).Should().NotBeNull();
        typeof(IEmailSender).Should().NotBeNull();
        typeof(RecipientFileReader).Should().NotBeNull();
        typeof(FileMessageTemplateLoader).Should().NotBeNull();
    }
}
```

**Step 2: Run the test to verify it fails**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter Project_exposes_core_services`
Expected: FAIL because the namespaces or types do not exist yet.

**Step 3: Add packages**

Run:

```powershell
dotnet add src/EmailSenderBot/EmailSenderBot.csproj package MailKit
dotnet add tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj package FluentAssertions
```

Expected: Package references are added successfully.

**Step 4: Add minimal types to satisfy the smoke test**

Create:

- `src/EmailSenderBot/Configuration/GmailSmtpOptions.cs`
- `src/EmailSenderBot/Email/IEmailSender.cs`
- `src/EmailSenderBot/Files/RecipientFileReader.cs`
- `src/EmailSenderBot/Files/FileMessageTemplateLoader.cs`

Use minimal implementations so the smoke test can compile.

**Step 5: Run the test to verify it passes**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter Project_exposes_core_services`
Expected: PASS

**Step 6: Commit**

```bash
git add .
git commit -m "chore: add project dependencies and core types"
```

### Task 3: Build recipient parsing with TDD

**Files:**
- Create: `tests/EmailSenderBot.Tests/Files/RecipientFileReaderTests.cs`
- Modify: `src/EmailSenderBot/Files/RecipientFileReader.cs`
- Create: `src/EmailSenderBot/Models/RecipientListResult.cs`

**Step 1: Write the failing tests**

```csharp
using FluentAssertions;
using EmailSenderBot.Files;

namespace EmailSenderBot.Tests.Files;

public class RecipientFileReaderTests
{
    [Fact]
    public void ReadRecipients_returns_all_valid_addresses()
    {
        var path = Path.GetTempFileName();
        File.WriteAllText(path, "first@example.com\nsecond@example.com");

        var reader = new RecipientFileReader();

        var result = reader.ReadRecipients(path);

        result.Should().BeEquivalentTo(new[]
        {
            "first@example.com",
            "second@example.com"
        });
    }

    [Fact]
    public void ReadRecipients_throws_when_a_line_is_not_a_valid_email()
    {
        var path = Path.GetTempFileName();
        File.WriteAllText(path, "first@example.com\ninvalid-email");

        var reader = new RecipientFileReader();

        var action = () => reader.ReadRecipients(path);

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*line 2*");
    }
}
```

**Step 2: Run the tests to verify they fail**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter RecipientFileReaderTests`
Expected: FAIL because the method does not exist or behavior is incomplete.

**Step 3: Write the minimal implementation**

Implement `ReadRecipients(string path)` to:

- verify the file exists,
- ignore blank lines,
- trim whitespace,
- validate each email address,
- throw an `InvalidOperationException` with the line number for invalid entries,
- throw when no recipients remain after parsing.

**Step 4: Run the tests to verify they pass**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter RecipientFileReaderTests`
Expected: PASS

**Step 5: Commit**

```bash
git add .
git commit -m "feat: parse recipients file"
```

### Task 4: Build message template loading with TDD

**Files:**
- Create: `tests/EmailSenderBot.Tests/Files/FileMessageTemplateLoaderTests.cs`
- Modify: `src/EmailSenderBot/Files/FileMessageTemplateLoader.cs`
- Create: `src/EmailSenderBot/Models/EmailMessageTemplate.cs`

**Step 1: Write the failing tests**

```csharp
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

        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*subject*");
    }
}
```

**Step 2: Run the tests to verify they fail**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter FileMessageTemplateLoaderTests`
Expected: FAIL because the loader behavior is not implemented.

**Step 3: Write the minimal implementation**

Implement `Load(string subjectPath, string bodyPath)` to:

- verify both files exist,
- read UTF-8 text,
- trim only for validation,
- preserve body formatting,
- throw clear `InvalidOperationException` messages when subject or body is empty.

**Step 4: Run the tests to verify they pass**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter FileMessageTemplateLoaderTests`
Expected: PASS

**Step 5: Commit**

```bash
git add .
git commit -m "feat: load message template from files"
```

### Task 5: Build environment-variable configuration with TDD

**Files:**
- Create: `tests/EmailSenderBot.Tests/Configuration/GmailSmtpOptionsReaderTests.cs`
- Create: `src/EmailSenderBot/Configuration/GmailSmtpOptionsReader.cs`
- Modify: `src/EmailSenderBot/Configuration/GmailSmtpOptions.cs`

**Step 1: Write the failing tests**

```csharp
using FluentAssertions;
using EmailSenderBot.Configuration;

namespace EmailSenderBot.Tests.Configuration;

public class GmailSmtpOptionsReaderTests
{
    [Fact]
    public void Read_returns_options_from_environment_variables()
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
}
```

**Step 2: Run the tests to verify they fail**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter GmailSmtpOptionsReaderTests`
Expected: FAIL because the reader does not exist or fields are missing.

**Step 3: Write the minimal implementation**

Implement:

- `GmailSmtpOptions` with `Email`, `AppPassword`, `Host`, and `Port`
- `GmailSmtpOptionsReader.Read()` to read and validate `GMAIL_EMAIL` and `GMAIL_APP_PASSWORD`
- fixed defaults of `smtp.gmail.com` and `587`

**Step 4: Run the tests to verify they pass**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter GmailSmtpOptionsReaderTests`
Expected: PASS

**Step 5: Commit**

```bash
git add .
git commit -m "feat: load gmail smtp options from environment"
```

### Task 6: Build orchestration with a fake sender using TDD

**Files:**
- Create: `tests/EmailSenderBot.Tests/Application/EmailDispatchServiceTests.cs`
- Create: `src/EmailSenderBot/Application/EmailDispatchService.cs`
- Create: `src/EmailSenderBot/Models/EmailSendRequest.cs`
- Create: `src/EmailSenderBot/Models/EmailSendResult.cs`
- Modify: `src/EmailSenderBot/Email/IEmailSender.cs`

**Step 1: Write the failing tests**

```csharp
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
            new[] { "first@example.com", "second@example.com" },
            "Hello",
            "World");

        var result = await service.SendToAllAsync(request, CancellationToken.None);

        result.SentCount.Should().Be(2);
        result.FailedCount.Should().Be(0);
    }

    private sealed class FakeEmailSender : IEmailSender
    {
        public Task SendAsync(string from, string to, string subject, string body, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }
}
```

**Step 2: Run the tests to verify they fail**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter EmailDispatchServiceTests`
Expected: FAIL because the application service and models do not exist yet.

**Step 3: Write the minimal implementation**

Implement:

- `IEmailSender.SendAsync(...)`
- `EmailSendRequest`
- `EmailSendResult`
- `EmailDispatchService.SendToAllAsync(...)` to iterate recipients, call the sender, and collect sent/failed counts

**Step 4: Run the tests to verify they pass**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter EmailDispatchServiceTests`
Expected: PASS

**Step 5: Commit**

```bash
git add .
git commit -m "feat: orchestrate multi-recipient dispatch"
```

### Task 7: Implement Gmail SMTP sending with TDD around the message builder

**Files:**
- Create: `tests/EmailSenderBot.Tests/Email/MimeMessageFactoryTests.cs`
- Create: `src/EmailSenderBot/Email/MimeMessageFactory.cs`
- Create: `src/EmailSenderBot/Email/GmailSmtpEmailSender.cs`

**Step 1: Write the failing tests**

```csharp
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
```

**Step 2: Run the tests to verify they fail**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter MimeMessageFactoryTests`
Expected: FAIL because the factory does not exist.

**Step 3: Write the minimal implementation**

Implement:

- `MimeMessageFactory.Create(...)` using MimeKit
- `GmailSmtpEmailSender` using `MailKit.Net.Smtp.SmtpClient`
- TLS connection to `smtp.gmail.com:587`
- authentication with `GmailSmtpOptions`

**Step 4: Run the tests to verify they pass**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter MimeMessageFactoryTests`
Expected: PASS

**Step 5: Commit**

```bash
git add .
git commit -m "feat: implement gmail smtp sender"
```

### Task 8: Wire the console entry point with TDD-friendly seams

**Files:**
- Create: `tests/EmailSenderBot.Tests/Application/ConsoleSummaryFormatterTests.cs`
- Create: `src/EmailSenderBot/Application/ConsoleSummaryFormatter.cs`
- Modify: `src/EmailSenderBot/Program.cs`

**Step 1: Write the failing tests**

```csharp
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
        var result = new EmailSendResult(2, 1, new[] { "bad@example.com" });

        var summary = formatter.Format(result);

        summary.Should().Contain("2 sent");
        summary.Should().Contain("1 failed");
        summary.Should().Contain("bad@example.com");
    }
}
```

**Step 2: Run the tests to verify they fail**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter ConsoleSummaryFormatterTests`
Expected: FAIL because the formatter or result shape is incomplete.

**Step 3: Write the minimal implementation**

Implement:

- `ConsoleSummaryFormatter.Format(...)`
- `Program.cs` to compose all services, load files from the project root, dispatch emails, print the summary, and return a non-zero exit code on setup failure

**Step 4: Run the tests to verify they pass**

Run: `dotnet test tests/EmailSenderBot.Tests/EmailSenderBot.Tests.csproj --filter ConsoleSummaryFormatterTests`
Expected: PASS

**Step 5: Commit**

```bash
git add .
git commit -m "feat: wire console email sender"
```

### Task 9: Add sample files and documentation

**Files:**
- Create: `recipients.txt`
- Create: `subject.txt`
- Create: `body.txt`
- Modify: `README.md`

**Step 1: Write the failing documentation expectation**

Open `README.md` and verify it does not yet explain:

- .NET installation
- environment variables
- sample file usage
- how to run the app

Expected: Required setup documentation is missing.

**Step 2: Write the minimal documentation and sample files**

Create:

- `recipients.txt` with `edsoncabraldev@gmail.com`
- `subject.txt` with a simple test subject
- `body.txt` with a simple test message

Document in `README.md`:

- how to install .NET 10,
- how to set `GMAIL_EMAIL` and `GMAIL_APP_PASSWORD`,
- the need for Gmail 2-Step Verification and an App Password,
- how to run `dotnet run --project src/EmailSenderBot/EmailSenderBot.csproj`

**Step 3: Manually verify the docs are complete**

Open `README.md`
Expected: A new user can set up and run the app without extra context.

**Step 4: Commit**

```bash
git add .
git commit -m "docs: add setup and usage instructions"
```

### Task 10: Verify the full build and perform the first real send

**Files:**
- Verify only

**Step 1: Run the full test suite**

Run: `dotnet test`
Expected: All tests pass.

**Step 2: Set environment variables for the real Gmail account**

Run in PowerShell:

```powershell
$env:GMAIL_EMAIL="eddson.cabral@gmail.com"
$env:GMAIL_APP_PASSWORD="your-16-digit-app-password"
```

Expected: Environment variables are available for the current shell session.

**Step 3: Run the console app**

Run: `dotnet run --project src/EmailSenderBot/EmailSenderBot.csproj`
Expected: The app sends a test email to `edsoncabraldev@gmail.com` and prints a success summary.

**Step 4: Check the final console output**

Expected: The summary reports the sent and failed totals accurately.

**Step 5: Commit**

```bash
git add .
git commit -m "test: verify end-to-end gmail send"
```

## Notes

- This workspace is not currently a git repository, so the commit steps will only work after `git init` or after moving the files into an existing repository.
- The SMTP integration should re-use a single authenticated connection for the whole batch in the first version.
- Keep automated tests offline; only the final manual verification should hit Gmail.
