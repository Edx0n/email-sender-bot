# Gmail Email Sender Design

**Date:** 2026-03-27

## Goal

Build a reusable C# console application that sends the same email to any number of recipients using Gmail SMTP with an App Password.

## Scope

The first version will:

- Read recipients from `recipients.txt`
- Read the subject from `subject.txt`
- Read the body from `body.txt`
- Read the Gmail sender address from `GMAIL_EMAIL`
- Read the Gmail App Password from `GMAIL_APP_PASSWORD`
- Send the message to each recipient listed in `recipients.txt`
- Print a console summary of sent and failed emails

The first manual test recipient will be `edsoncabraldev@gmail.com`.

## Recommended Approach

Use a C# console application with the `MailKit` library.

### Why this approach

- It is simple to run locally
- It matches the user's requirement for Gmail SMTP with an App Password
- `MailKit` is a better choice for new development than `System.Net.Mail.SmtpClient`
- It keeps the first version small while staying reusable for many recipients

## Alternatives Considered

### 1. C# console app with `MailKit`

Recommended.

Pros:

- Modern library for SMTP
- Good fit for Gmail
- Straightforward to test by separating orchestration from transport

Cons:

- Adds one NuGet dependency

### 2. C# console app with `System.Net.Mail.SmtpClient`

Not recommended.

Pros:

- Built into .NET

Cons:

- Microsoft does not recommend it for new development

### 3. Gmail API with OAuth2

Not chosen for the first version.

Pros:

- Stronger long-term authentication model

Cons:

- Much more setup and complexity
- Not aligned with the user's request for a simple SMTP + App Password solution

## Architecture

The app will stay intentionally small and use a few focused classes:

- `Program` for startup and orchestration
- `RecipientFileReader` to load and validate `recipients.txt`
- `FileMessageTemplateLoader` to load `subject.txt` and `body.txt`
- `GmailSmtpEmailSender` to send emails through Gmail SMTP using `MailKit`
- Small configuration and result models to keep behavior explicit and testable

## Data Flow

1. Read `GMAIL_EMAIL` and `GMAIL_APP_PASSWORD`
2. Read `recipients.txt`, `subject.txt`, and `body.txt`
3. Validate all required inputs
4. Parse recipient emails from the file
5. Connect once to `smtp.gmail.com` on port `587` using TLS
6. Send the same message sequentially to each recipient
7. Print a final summary with sent and failed counts

## Error Handling

### Fail fast

The app should stop immediately when:

- `GMAIL_EMAIL` is missing
- `GMAIL_APP_PASSWORD` is missing
- `recipients.txt` is missing
- `subject.txt` is missing
- `body.txt` is missing
- `recipients.txt` has no valid recipient lines
- `subject.txt` is empty
- `body.txt` is empty
- Any recipient line has an invalid email format

### Continue per recipient

If sending fails for a specific recipient:

- Record the failure
- Continue sending to the next recipient
- Include the failure in the final summary

## File Layout

Planned project files:

- `src/EmailSenderBot/Program.cs`
- `src/EmailSenderBot/...` supporting services and models
- `tests/EmailSenderBot.Tests/...` unit tests
- `recipients.txt`
- `subject.txt`
- `body.txt`
- `README.md`

## Testing Strategy

Automated tests will cover:

- Recipient file parsing
- Subject/body file loading
- Validation for missing files and empty content
- Validation for invalid email addresses
- Orchestration behavior with a fake sender

Manual verification will cover:

- A real Gmail SMTP send using environment variables
- A first test send to `edsoncabraldev@gmail.com`

## Environment and Setup Notes

- The machine currently does not have the .NET SDK installed
- The implementation should include installation/setup guidance
- Gmail App Passwords require 2-Step Verification on the Gmail account

## External References

- Google App Passwords: https://support.google.com/mail/answer/185833?hl=en
- Google SMTP settings: https://support.google.com/a/answer/176600?hl=pt-br
- Microsoft .NET support policy: https://dotnet.microsoft.com/en-us/platform/support/policy
- Microsoft `SmtpClient` guidance: https://learn.microsoft.com/en-us/dotnet/api/system.net.mail.smtpclient?view=net-9.0
