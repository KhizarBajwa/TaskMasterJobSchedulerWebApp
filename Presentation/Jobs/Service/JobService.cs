using Core.Entities;
#if !DEMO
using Quartz;
#endif

namespace Presentation.Jobs.Service;

#if DEMO
// The preview runs jobs only when you press Run.
public class JobService(ReminderRunner runner) : IJobService
{
    public Task<Dictionary<int, DateTimeOffset>> RunningJobsAsync() =>
        Task.FromResult(new Dictionary<int, DateTimeOffset>());

    public bool IsValid(JobSchedule schedule) => schedule.TriggerType is "Daily" or "Simple";
    public Task SyncAsync(JobSchedule schedule) => Task.CompletedTask;
    public Task RemoveAsync(int id) => Task.CompletedTask;
    public Task RunAsync(JobSchedule schedule) => runner.RunAsync(schedule.JobId);
}
#else
public class JobService(ISchedulerFactory factory) : IJobService
{
    public async Task<Dictionary<int, DateTimeOffset>> RunningJobsAsync()
    {
        var scheduler = await factory.GetScheduler();
        var running = await scheduler.GetCurrentlyExecutingJobs();
        var started = new Dictionary<int, DateTimeOffset>();
        foreach (var job in running)
            started[job.MergedJobDataMap.GetInt("JobId")] = job.FireTimeUtc;
        return started;
    }

    // The database ID stays the same when a user renames a job.
    private static JobKey Key(int id) => new(id.ToString(), "TaskMaster");

    public bool IsValid(JobSchedule schedule) => schedule.TriggerType switch
    {
        "Daily" or "Simple" => true,
        "Cron" => !string.IsNullOrWhiteSpace(schedule.CronTriggerExpression) && CronExpression.IsValidExpression(schedule.CronTriggerExpression),
        _ => false
    };

    public async Task SyncAsync(JobSchedule schedule)
    {
        if (!schedule.IsActive || schedule.IsCancelled)
        {
            await RemoveAsync(schedule.JobId);
            return;
        }

        var key = Key(schedule.JobId);
        var job = JobBuilder.Create<TimesheetReminderJob>().WithIdentity(key)
            .UsingJobData("JobId", schedule.JobId).Build();
        var trigger = TriggerBuilder.Create().WithIdentity(key.Name, key.Group).ForJob(key);
        var next = schedule.TriggerType switch
        {
            "Cron" when schedule.CronTriggerExpression != null =>
                trigger.WithCronSchedule(schedule.CronTriggerExpression).Build(),
            "Daily" => trigger.WithCronSchedule("0 0 9 * * ?").Build(),
            "Simple" => trigger.StartAt(DateTimeOffset.UtcNow.AddDays(1))
                .WithSimpleSchedule(s => s.WithIntervalInHours(24).RepeatForever()).Build(),
            _ => throw new ArgumentException("Unknown schedule type.")
        };
        var scheduler = await factory.GetScheduler();
        await scheduler.ScheduleJob(job, new ITrigger[] { next }, true);
    }

    public async Task RemoveAsync(int id)
    {
        var scheduler = await factory.GetScheduler();
        await scheduler.DeleteJob(Key(id));
    }

    public async Task RunAsync(JobSchedule schedule)
    {
        var scheduler = await factory.GetScheduler();
        await scheduler.TriggerJob(Key(schedule.JobId));
    }
}
#endif
