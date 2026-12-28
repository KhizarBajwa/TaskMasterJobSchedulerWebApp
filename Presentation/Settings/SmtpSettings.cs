using Core.Interfaces.Settings;

namespace Presentation.Settings;

public class SmtpSettings(IConfiguration config) : ISmtpSettings
{
    public string SmtpHost => config["Smtp:Host"] ?? "";
    public string SmtpPort => config["Smtp:Port"] ?? "587";
    public string SmtpUserName => config["Smtp:Username"] ?? "";
    public string SmtpPassword => config["Smtp:Password"] ?? "";
    public string SmtpEmailFrom => config["Smtp:From"] ?? "";
    public string SmtpEmailTo => config["Smtp:To"] ?? "";
    public string SmtpEmailCc => config["Smtp:Cc"] ?? "";
}
