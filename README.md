# TaskMaster

**A job scheduler for timesheet reminders** built with ASP.NET Core MVC, .NET 11, Quartz and SQL Server.

Schedule reminders, pause or resume them, and check when each run finished. The local demo lets you try the workflow without a database or email account.

[Run the demo](#run-locally) · [Configure SQL Server and email](#full-configuration) · [Explore the code](#code-map)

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
