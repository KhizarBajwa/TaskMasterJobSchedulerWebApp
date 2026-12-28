using Core.Entities.TimesheetReminder;
using Core.Interfaces.Services;
using static System.Net.WebUtility;

namespace Application.UseCases;

public class EmailFormatterService(IEmailTemplateService templates) : IEmailFormatterService
{
    public string GeneratedTimesheetReminderEmailBody(string supervisorName, List<Employee> employees)
    {
        var rows = employees.Select(e =>
            $"<tr><td>{HtmlEncode(e.EmployeeID)}</td><td>{HtmlEncode(e.EmployeeName)}</td><td>{HtmlEncode(e.Email)}</td></tr>");
        return templates.GetTimesheetReminderEmailTemplate()
            .Replace("{YourCompanyName}", "TaskMaster")
            .Replace("{SupervisorName}", HtmlEncode(supervisorName))
            .Replace("{EmployeeRows}", string.Join("\n", rows));
    }
}
