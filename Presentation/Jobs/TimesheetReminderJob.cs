using Core.Entities;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
#if !DEMO
using Quartz;
#endif

namespace Presentation.Jobs;

#if !DEMO
[DisallowConcurrentExecution]
public class TimesheetReminderJob(ReminderRunner runner) : IJob
{
    public Task Execute(IJobExecutionContext context) =>
        runner.RunAsync(context.MergedJobDataMap.GetInt("JobId"));
}
#endif

public class ReminderRunner(IJobScheduleRepository schedules, IJobRunLogRepository runs,
    INotificationService notifications)
{
    public async Task RunAsync(int id)
    {
        var job = await schedules.GetByIdAsync(id);
        if (job is null || !job.IsActive || job.IsCancelled) return;

        var run = new JobRunLog
        {
            JobSchedule_JobId = id, JobSchedule = job, Server = Environment.MachineName,
            StartDate = DateTime.UtcNow, StatusId = JobRunLog.Running
        };
        await runs.AddAsync(run);
        try
        {
            await notifications.SendTimeSheetReminderEmail(run.JobRunId);
            run.StatusId = JobRunLog.Completed;
        }
        catch
        {
            run.StatusId = JobRunLog.Failed;
            throw;
        }
        finally
        {
            // Update the original row even when delivery fails.
            run.EndDate = DateTime.UtcNow;
            await runs.UpdateAsync(run);
        }
    }
}
