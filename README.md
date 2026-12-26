# TaskMaster · Job scheduling and timesheet reminders

**ASP.NET Core MVC · .NET 8 · Quartz · Entity Framework Core · SQL Server**

TaskMaster lets a supervisor manage recurring jobs and review their execution history. The timesheet reminder shows how a schedule becomes an email and how the application records the outcome.

## Follow one reminder

1. [JobSchedulesController](Presentation/Controllers/JobSchedulesController.cs) handles schedule management in the web interface.
2. [Program.cs](Presentation/Program.cs) configures Quartz and builds triggers from stored schedules, including cron expressions.
3. [TimesheetReminderJob](Presentation/Jobs/TimesheetReminderJob.cs) creates a run log and calls the [notification service](Application/UseCases/NotificationService.cs).
4. [JobRunLogController](Presentation/Controllers/JobRunLogController.cs) exposes the execution history for review.

## Explore the solution

| Layer | Responsibility |
| --- | --- |
| [Core](Core/) | Schedule and execution models, repository contracts |
| [Application](Application/) | Notification workflow and email formatting |
| [Infrastructure](Infrastructure/) | Database access, migrations and email delivery |
| [Presentation](Presentation/) | MVC views, controllers, scheduled jobs and email templates |

## Local development

Use the .NET 8 SDK and a development SQL Server database. Configure `ConnectionStrings__DefaultConnection` locally, review the [migrations](Infrastructure/Migrations/), and point SMTP at a test inbox before starting the scheduler.

```sh
dotnet build TaskMasterJobSchedulerWebApp.sln
dotnet run --project Presentation
```

[Browse selected projects](https://github.com/KhizarBajwa/khizarbajwa.github.io#selected-work)
