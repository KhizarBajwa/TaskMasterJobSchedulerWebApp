# TaskMaster · .NET 11

A four-layer ASP.NET Core MVC app for scheduling timesheet reminders and reviewing runs. Based on [the original project](https://github.com/KhizarBajwa/TaskMasterJobSchedulerWebApp/tree/b12e492b1340e8fa70c7f55f15e13568e971aaf9).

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
