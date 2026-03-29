namespace EmailSenderBot.Files;

public sealed class RecipientFileReader
{
    public IReadOnlyList<string> ReadRecipients(string path)
    {
        if (!File.Exists(path))
        {
            throw new InvalidOperationException("The recipients file was not found.");
        }

        var recipients = new List<string>();
        var lines = File.ReadAllLines(path);

        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index].Trim();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                var address = new System.Net.Mail.MailAddress(line);
                recipients.Add(address.Address);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException($"Invalid email address at line {index + 1}.");
            }
        }

        if (recipients.Count == 0)
        {
            throw new InvalidOperationException("No recipients were found in the recipients file.");
        }

        return recipients;
    }
}
