#if DEMO
using Core.Entities;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using System.Collections.Concurrent;

namespace Presentation.Jobs;

public class PreviewMail(ILogger<PreviewMail> logger) : IEmailService
{
    public Task SendEmailAsync(string emailTo, string emailSubject, string emailBody,
        string? emailCc = null, string? attachment = null, bool includeAlternateview = false)
    {
        logger.LogInformation("Preview only. No email sent for {Subject}", emailSubject);
        return Task.CompletedTask;
    }
}

public class DemoSchedules : IJobScheduleRepository
{
    private int lastId = 1;
    private readonly ConcurrentDictionary<int, JobSchedule> jobs = new();

    private readonly IJobRunLogRepository runs;
    public DemoSchedules(IJobRunLogRepository history)
    {
        runs = history;
        jobs[1] = new JobSchedule
        {
            JobId = 1, JobName = "Timesheet reminder", JobGroup = "Payroll", Description = "Weekly review",
            TriggerName = "Morning", TriggerType = "Daily", NumberOfThreads = "1",
            IsActive = true, CreatedAt = DateTime.UtcNow
        };
    }

    public Task<IEnumerable<JobSchedule>> GetAllAsync() => Task.FromResult(jobs.Values.AsEnumerable());
    public Task<IEnumerable<JobSchedule>> GetActiveJobSchedulesAsync() =>
        Task.FromResult(jobs.Values.Where(j => j.IsActive && !j.IsCancelled));
    public Task<JobSchedule> GetByIdAsync(int id) => Task.FromResult(jobs.GetValueOrDefault(id)!);

    public Task AddAsync(JobSchedule job)
    {
        job.JobId = Interlocked.Increment(ref lastId);
        return UpdateAsync(job);
    }

    public Task UpdateAsync(JobSchedule job)
    {
        jobs[job.JobId] = job;
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        jobs.TryRemove(id, out _);
        foreach (var run in await runs.GetAllAsync())
            if (run.JobSchedule_JobId == id) await runs.DeleteAsync(run.JobRunId);
    }
}

public class DemoRuns : IJobRunLogRepository
{
    private int lastId;
    private readonly ConcurrentDictionary<int, JobRunLog> runs = new();
    public Task<IEnumerable<JobRunLog>> GetAllAsync() => Task.FromResult(runs.Values.AsEnumerable());
    public Task<JobRunLog> GetByIdAsync(int id) => Task.FromResult(runs.GetValueOrDefault(id)!);

    public Task AddAsync(JobRunLog run)
    {
        run.JobRunId = Interlocked.Increment(ref lastId);
        return UpdateAsync(run);
    }

    public Task UpdateAsync(JobRunLog run)
    {
        runs[run.JobRunId] = run;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        runs.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
#endif
