using System.Net;
using System.Net.Mail;
using Library.Services.Interfaces.Services;

namespace Library.Services;

public sealed class EmailService : IEmailService
{
    private readonly string _smtpServer;
    private readonly int _smtpPort;
    private readonly string _smtpUsername;
    private readonly string _smtpPassword;
    private readonly string _fromAddress;
    private readonly bool _useSsl;

    public EmailService(
        string smtpServer,
        int smtpPort,
        string smtpUsername,
        string smtpPassword,
        string fromAddress,
        bool useSsl = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nameof(smtpServer));
        ArgumentException.ThrowIfNullOrWhiteSpace(nameof(smtpUsername));
        ArgumentException.ThrowIfNullOrWhiteSpace(nameof(smtpPassword));
        ArgumentException.ThrowIfNullOrWhiteSpace(nameof(fromAddress));

        _smtpServer = smtpServer;
        _smtpPort = smtpPort;
        _smtpUsername = smtpUsername;
        _smtpPassword = smtpPassword;
        _fromAddress = fromAddress;
        _useSsl = useSsl;
    }

    public void SendEmail(
        string toAddress,
        string subject,
        string body,
        bool isHtml = false,
        string[]? ccAddress = null,
        string[]? bccAddress = null,
        string[]? attachmentFilePaths = null)
        => SendEmail(new[] { toAddress }, subject, body, isHtml, ccAddress, bccAddress, attachmentFilePaths);

    public void SendEmail(
        string[] toAddress,
        string subject,
        string body,
        bool isHtml = false,
        string[]? ccAddress = null,
        string[]? bccAddress = null,
        string[]? attachmentFilePaths = null)
        => SendEmailAsync(toAddress, subject, body, isHtml, ccAddress, bccAddress, attachmentFilePaths)
            .GetAwaiter()
            .GetResult();

    public async Task SendEmailAsync(
        string toAddress,
        string subject,
        string body,
        bool isHtml = false,
        string[]? ccAddress = null,
        string[]? bccAddress = null,
        string[]? attachmentFilePaths = null)
        => await SendEmailAsync(new[] { toAddress }, subject, body, isHtml, ccAddress, bccAddress, attachmentFilePaths);

    public async Task SendEmailAsync(
        string[] toAddress,
        string subject,
        string body,
        bool isHtml = false,
        string[]? ccAddress = null,
        string[]? bccAddress = null,
        string[]? attachmentFilePaths = null)
    {
        ValidateEmailInput(toAddress, subject, body, ccAddress, bccAddress, attachmentFilePaths);

        try
        {
            using var message = new MailMessage();
            message.From = new MailAddress(_fromAddress);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = isHtml;

            foreach (var address in toAddress)
                message.To.Add(address);

            if (ccAddress != null)
            {
                foreach (var address in ccAddress)
                    message.CC.Add(address);
            }

            if (bccAddress != null)
            {
                foreach (var address in bccAddress)
                    message.Bcc.Add(address);
            }

            if (attachmentFilePaths != null)
            {
                foreach (var filePath in attachmentFilePaths)
                {
                    message.Attachments.Add(new Attachment(filePath));
                }
            }

            using var client = new SmtpClient(_smtpServer, _smtpPort);
            client.Credentials = new NetworkCredential(_smtpUsername, _smtpPassword);
            client.EnableSsl = _useSsl;

            await client.SendMailAsync(message);
        }
        catch (SmtpException ex)
        {
            throw new InvalidOperationException("Failed to send email via SMTP.", ex);
        }
    }

    private static void ValidateEmailInput(
        string[] toAddress,
        string subject,
        string body,
        string[]? ccAddress,
        string[]? bccAddress,
        string[]? attachmentFilePaths)
    {
        if (toAddress == null || toAddress.Length == 0)
            throw new ArgumentException("At least one recipient email is required.", nameof(toAddress));

        if (toAddress.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Recipient email address cannot be empty.", nameof(toAddress));

        if (ccAddress != null && ccAddress.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("CC email address cannot be empty.", nameof(ccAddress));

        if (bccAddress != null && bccAddress.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("BCC email address cannot be empty.", nameof(bccAddress));

        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Email subject cannot be empty.", nameof(subject));

        if (string.IsNullOrWhiteSpace(body))
            throw new ArgumentException("Email body cannot be empty.", nameof(body));

        if (attachmentFilePaths != null)
        {
            foreach (var path in attachmentFilePaths)
            {
                if (string.IsNullOrWhiteSpace(path))
                    throw new ArgumentException("Attachment path cannot be empty.", nameof(attachmentFilePaths));

                if (!File.Exists(path))
                    throw new FileNotFoundException("Attachment file not found.", path);
            }
        }
    }
}