# EmailSenderBot

Small C# console application that sends the same email to many recipients using Gmail SMTP and an App Password.

## Requirements

- Windows with the .NET 10 SDK installed
- A Gmail account with 2-Step Verification enabled
- A Gmail App Password

## Files

- `recipients.txt`: one email address per line
- `subject.txt`: the email subject
- `body.txt`: the email body

The repository already includes a first test recipient:

- `edsoncabraldev@gmail.com`

## Environment Variables

Set these before running the app:

```powershell
$env:GMAIL_EMAIL="your-gmail-address@gmail.com"
$env:GMAIL_APP_PASSWORD="your-16-digit-app-password"
```

## Run

From the project root:

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' run --project .\src\EmailSenderBot\EmailSenderBot.csproj
```

## Test

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' test .\tests\EmailSenderBot.Tests\EmailSenderBot.Tests.csproj
```

## Notes

- Gmail App Passwords require 2-Step Verification on the account.
- The app reads `recipients.txt`, `subject.txt`, and `body.txt` from the project root.
- Invalid recipient lines, empty message files, and missing environment variables fail fast with clear errors.
- Per-recipient send failures are reported in the final summary and do not stop the rest of the batch.
