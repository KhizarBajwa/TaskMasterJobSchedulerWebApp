using Core.Interfaces.Services;

namespace Infrastructure.Services;

public class EmailTemplateService : IEmailTemplateService
{
    public string GetTimesheetReminderEmailTemplate() => File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "EmailTemplates", "TimesheetReminderEmailTemplate.html"));
}
