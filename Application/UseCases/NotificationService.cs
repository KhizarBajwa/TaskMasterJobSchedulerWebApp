using Core.Entities.TimesheetReminder;
using Core.Interfaces.Services;
using Core.Interfaces.Settings;

namespace Application.UseCases;

public class NotificationService(IEmailFormatterService formatter, IEmailService mail, ISmtpSettings settings)
    : INotificationService
{
    public Task SendTimeSheetReminderEmail(int jobRunId)
    {
        // Keep the sample list until the employee database is connected.
        List<Employee> employees =
        [
            new() { EmployeeID = "E001", EmployeeName = "John Doe", Email = "john@example.com" },
            new() { EmployeeID = "E002", EmployeeName = "Jane Smith", Email = "jane@example.com" }
        ];
        var body = formatter.GeneratedTimesheetReminderEmailBody("Supervisor", employees);
        return mail.SendEmailAsync(settings.SmtpEmailTo, $"Timesheet reminder #{jobRunId}", body, settings.SmtpEmailCc);
    }
}
