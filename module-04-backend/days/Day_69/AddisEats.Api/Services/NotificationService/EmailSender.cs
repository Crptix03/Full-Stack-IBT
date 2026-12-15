using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationService;

public class EmailSender : IEmailSender
{
    private readonly string _outboxFolder;
    public EmailSender(IWebHostEnvironment environment)
    {
        _outboxFolder = Path.Combine(environment.ContentRootPath, "Outbox");
        Directory.CreateDirectory(_outboxFolder);
    }

    public async Task<string> SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var fileName = $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.eml";
        var filePath = Path.Combine(_outboxFolder, fileName);

        const string boundary = "Email_Boundary";
        const string crlf = "\r\n";

        var planTextBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(message.TextBody), Base64FormattingOptions.InsertLineBreaks);
        var htmlTextBase64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(message.HtmlBody), Base64FormattingOptions.InsertLineBreaks);

        var emailContent = string.Join(crlf, $"To: {message.To}",
            $"Subject: {message.Subject}",
            "MIME-Version: 1.0",
            $"Content-Type: multipart/alternative; boundary=\"{boundary}\"",
            "",
            $"--{boundary}",

            "Content-Type: text/plain; charset=\"utf-8\"",
            "Content-Transfer-Encoding: base64", "",
            planTextBase64,

            $"--{boundary}",

            "Content-Type: text/html; charset=\"utf-8\"",
            "Content-Transfer-Encoding: base64", "",
            htmlTextBase64, 

            $"--{boundary}--");

        await File.WriteAllTextAsync(filePath, emailContent, new System.Text.UTF8Encoding(false), cancellationToken);

        return fileName;
    }
}