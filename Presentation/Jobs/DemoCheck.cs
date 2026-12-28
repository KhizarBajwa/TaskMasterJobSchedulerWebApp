#if DEMO
using Core.Entities;
using Core.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers;
using Presentation.Jobs.Service;

namespace Presentation.Jobs;

public static class DemoCheck
{
    public static async Task RunAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var schedules = provider.GetRequiredService<IJobScheduleRepository>();
        var runs = provider.GetRequiredService<IJobRunLogRepository>();
        var controller = new JobSchedulesController(schedules, provider.GetRequiredService<IJobService>());

        static void Check(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException(name);
            Console.WriteLine($"Passed: {name}");
        }

        var input = new JobSchedule
        {
            JobName = "Payroll review", JobGroup = "Office",
            TriggerType = "Daily", TriggerName = "Morning"
        };
        await controller.Create(input);
        var job = (await schedules.GetAllAsync()).Single(j => j.JobName == input.JobName);
        Check(job.IsActive, "create");
        int id = job.JobId;
        input.JobId = id;
        input.JobName = "Expense review";
        await controller.Edit(id, input);
        Check((await schedules.GetByIdAsync(id)).JobName == input.JobName, "edit");
        var index = (ViewResult)await controller.Index();
        Check(index.ViewData.ContainsKey("Running"), "running jobs on dashboard");
        await controller.Change(id, "pause");
        Check(await controller.Change(id, "run") is BadRequestResult, "paused job cannot run");
        await controller.Change(id, "resume");
        await controller.Change(id, "run");
        var run = (await runs.GetAllAsync()).Single();
        Check(run.JobSchedule_JobId == id && run.StatusId == JobRunLog.Completed, "run and log");
        var runner = new ReminderRunner(schedules, runs, new FailedReminder());
        try
        {
            await runner.RunAsync(id);
            throw new InvalidOperationException("The failed reminder was marked as successful.");
        }
        catch (IOException)
        {
            var history = (await runs.GetAllAsync()).ToList();
            Check(history.Count == 2 && history.Any(row => row.StatusId == JobRunLog.Failed),
                "failed reminder has one log entry");
        }
        await controller.Change(id, "stop");
        Check((await schedules.GetByIdAsync(id)).IsCancelled, "stop");
        await controller.DeleteConfirmed(id);
        Check((await schedules.GetAllAsync()).Count() == 1 && !(await runs.GetAllAsync()).Any(), "delete");
    }

    private class FailedReminder : Core.Interfaces.Services.INotificationService
    {
        public Task SendTimeSheetReminderEmail(int jobRunId) =>
            Task.FromException(new IOException("Simulated email failure."));
    }
}
#endif
