using System.Net;
using System.Net.Mail;
using Core.Interfaces.Services;
using Core.Interfaces.Settings;

namespace Infrastructure.Services;

public class EmailService(ISmtpSettings settings) : IEmailService
{
    public async Task SendEmailAsync(string emailTo, string emailSubject, string emailBody,
        string? emailCc = null, string? attachment = null, bool includeAlternateview = false)
    {
        using var message = new MailMessage(settings.SmtpEmailFrom, emailTo, emailSubject, emailBody)
        {
            IsBodyHtml = true
        };
        if (!string.IsNullOrWhiteSpace(emailCc)) message.CC.Add(emailCc);
        if (!string.IsNullOrEmpty(attachment)) message.Attachments.Add(new Attachment(attachment));
        if (includeAlternateview)
            message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(emailSubject, null, "text/plain"));

        using var client = new SmtpClient(settings.SmtpHost, int.Parse(settings.SmtpPort)) { EnableSsl = true };
        if (!string.IsNullOrEmpty(settings.SmtpUserName))
            client.Credentials = new NetworkCredential(settings.SmtpUserName, settings.SmtpPassword);
        await client.SendMailAsync(message);
    }
}
