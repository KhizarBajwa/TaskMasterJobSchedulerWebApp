# TaskMaster

**A job scheduler for timesheet reminders** built with ASP.NET Core MVC, .NET 11, Quartz and SQL Server.

Schedule reminders, pause or resume them, and check when each run finished. The local demo lets you try the workflow without a database or email account.

[Job examples](#what-can-taskmaster-run) · [Run the demo](#run-locally) · [Configure SQL Server and email](#full-configuration) · [Explore the code](#code-map)

![Schedules dashboard showing a paused payroll reminder and the controls to resume, edit or delete it](docs/screenshots/schedules.svg)

### From schedule to run history

Select **Timesheet reminder** to review the schedule. Choose **Edit** to change the timing, then **Resume** and **Run now** to test it. Open **Run history** to see the result.

<table>
<tr>
<td width="50%" valign="top">
<strong>Edit a schedule</strong><br><br>
<a href="docs/screenshots/edit.svg"><img src="docs/screenshots/edit.svg" alt="Edit form with the payroll group and a daily 9 AM trigger" width="100%"></a>
</td>
<td width="50%" valign="top">
<strong>Schedule details</strong><br><br>
<a href="docs/screenshots/details.svg"><img src="docs/screenshots/details.svg" alt="Details for the payroll timesheet reminder" width="100%"></a>
<br><br>
<strong>Run history</strong><br><br>
<a href="docs/screenshots/run-history.png"><img src="docs/screenshots/run-history.png" alt="Completed reminder with its start and end times in UTC" width="100%"></a>
</td>
</tr>
</table>

*These screens show the local demo. A completed run means the reminder was prepared. No email was sent.*

## What can TaskMaster run?

A **job** is the work to do. A **schedule** tells TaskMaster when to do it. Today, every schedule runs the same timesheet reminder. Changing its name or timing still runs that reminder.

| Start here | When it runs | What happens |
| --- | --- | --- |
| **1. Preview a reminder** | Click **Run now** in the demo | Builds an email from sample employee records and logs the result without sending it. |
| **2. Send a daily reminder** | Daily at 9 AM, server time | The full app sends the reminder to the configured email address. |
| **3. Repeat every 24 hours** | First run 24 hours after registration | The interval starts over when the schedule is registered again, including after a restart. |
| **4. Send a weekly reminder** | Fridays at 3 PM with Quartz cron `0 0 15 ? * FRI` | Uses the same email job on a custom timetable. |

The full app needs SQL Server and an SMTP server. It still uses sample employees, so use a test inbox until you connect a real timesheet system.

### Other jobs you could build

These examples require new code. To support several kinds of work, add a job type to the schedule form and have [JobService](Presentation/Jobs/Service/JobService.cs) select the matching Quartz job. The existing schedule controls and run history can be reused.

| Complexity | Examples | What you would add |
| --- | --- | --- |
| Basic | Birthday greetings, meeting reminders, subscription renewals, certificate expiry notices | A source of dates and recipients, plus a message template |
| Basic | Website availability checks, low disk space alerts, stale file warnings | A check, a threshold and an alert recipient |
| Intermediate | Daily sales summaries, weekly attendance reports, monthly CSV exports, inventory snapshots | Database queries, report formatting and a delivery destination |
| Intermediate | Missing timesheet reminders, overdue invoice notices, low stock alerts, support ticket escalations | Rules for deciding who needs a message and a record of notices already sent |
| Intermediate | Temporary file cleanup, log archiving, expired session removal | Retention rules, a preview of affected records and a recovery plan |
| Advanced | CRM synchronization, order imports, catalog updates, warehouse data transfers | API access, field mapping, progress tracking and duplicate prevention |
| Advanced | Backup verification, data quality checks, payment reconciliation | Independent checks, exception reports and a way to retry failed steps safely |
| Multi-step | Payroll close, month-end reporting, employee onboarding | Dependent steps, approvals, saved progress and a way to resume after failure |

**Payroll close** is the most complex example here. A workflow could check for missing timesheets, notify each supervisor, wait for corrections, escalate unresolved entries, and export approved hours. If the export fails, retry that step without sending the reminders again.

## Run locally

Install the .NET 11 SDK. Double-click **Run-Demo.cmd** on Windows, then open http://localhost:5245. The launcher builds the demo and checks the main workflow before starting the server.

Alternatively, from this directory run

```sh
dotnet build Presentation -p:Demo=true
dotnet Presentation/bin/demo/Debug/net11.0/Presentation.dll --self-test
cd Presentation
dotnet bin/demo/Debug/net11.0/Presentation.dll --urls http://localhost:5245
```

The demo uses memory and manual runs. It renders the reminder template without sending mail. A restart clears demo data. Use **Run now**, then check **Run history**. Pause prevents runs until you resume. Stop marks a schedule as cancelled. Deleting a schedule also deletes its runs.

## Full configuration

Use a development SQL Server and a test SMTP account. The sample employee list is still in Application/UseCases/NotificationService.cs. Do not send those sample reminders to real staff. The UI has no sign-in, so keep it on localhost.

Set environment variables for ConnectionStrings__DefaultConnection, Smtp__Host, Smtp__Port, Smtp__Username, Smtp__Password, Smtp__From and Smtp__To. Smtp__Cc is optional. Use SMTP with STARTTLS. Keep credentials outside Git.

With NuGet access and the EF Core 11 CLI installed, review the existing migrations and apply them to a new test database.

```sh
dotnet build TaskMasterJobSchedulerWebApp.sln
dotnet ef database update --project Infrastructure --startup-project Presentation
dotnet run --project Presentation --no-launch-profile --urls http://localhost:5245
```

Quartz runs daily jobs at 09:00 server time. Simple jobs run every 24 hours from registration, so restarting resets that interval. Cron uses Quartz syntax. Each schedule runs one reminder at a time. The legacy thread count field is retained for compatibility. Schedule changes update Quartz after saving. The default build requires SQL Server and Quartz. The demo excludes both.

## Code map

- **Core** contains the entities and interfaces.
- **Application** prepares and formats reminders.
- **Infrastructure** stores schedules and logs, reads templates and delivers mail.
- **Presentation** handles forms, schedules jobs, and displays run history.

The original text diagrams describe the 2024 design. The current reminder workflow is in Presentation/Jobs/TimesheetReminderJob.cs.

[Original .NET 8 version](https://github.com/KhizarBajwa/TaskMasterJobSchedulerWebApp/tree/b12e492b1340e8fa70c7f55f15e13568e971aaf9)
