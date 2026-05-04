namespace Library.Services.Interfaces.Services;

    public interface IEmailService
    {
       void SendEmail(
            string toAddress,
            string subject,
            string body,
            bool isHtml = false,
            string[]? ccAddress = null,
            string[]? bccAddress = null,
            string[]? attachmentFilePaths = null);
        void SendEmail(
            string[] toAddress,
            string subject,
            string body,
            bool isHtml = false,
            string[]? ccAddress = null,
            string[]? bccAddress = null,
            string[]? attachmentFilePaths = null);
        Task SendEmailAsync(
            string toAddress,
            string subject,
            string body,
            bool isHtml = false,
            string[]? ccAddress = null,
            string[]? bccAddress = null,
            string[]? attachmentFilePaths = null);
        Task SendEmailAsync(
            string[] toAddress,
            string subject,
            string body,
            bool isHtml = false,
            string[]? ccAddress = null,
            string[]? bccAddress = null,
            string[]? attachmentFilePaths = null);
    }