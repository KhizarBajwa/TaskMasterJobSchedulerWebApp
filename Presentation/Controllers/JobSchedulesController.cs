using Core.Entities;
using Core.Entities.TimesheetReminder;
using Core.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
using Presentation.Jobs.Service;

namespace Presentation.Controllers;

public class JobSchedulesController(IJobScheduleRepository schedules, IJobService jobs,
    IExecutionLogRepository? history = null) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewData["Running"] = await jobs.RunningJobsAsync();
        var list = await schedules.GetAllAsync();
        return View(list.OrderBy(job => job.JobName));
    }

    public IActionResult Create() => View(new JobSchedule { JobGroup = "Default", TriggerType = "Daily" });
    public Task<IActionResult> Edit(int id) => Show(id);
    public Task<IActionResult> Details(int id) => Show(id);
    public Task<IActionResult> Delete(int id) => Show(id);

    private async Task<IActionResult> Show(int id)
    {
        var job = await schedules.GetByIdAsync(id);
        return job is null ? NotFound() : View(job);
    }

    [HttpPost]
    public Task<IActionResult> Create(JobSchedule job) => Save(job, null);

    [HttpPost]
    public Task<IActionResult> Edit(int id, JobSchedule job) => Save(job, id);

    private async Task<IActionResult> Save(JobSchedule input, int? id)
    {
        if ((id ?? 0) != input.JobId) return BadRequest();
        if (!jobs.IsValid(input))
            ModelState.AddModelError("", "Choose a supported trigger and check the cron expression.");
        if (!ModelState.IsValid) return View(input);

        var job = new JobSchedule { CreatedAt = DateTime.UtcNow, IsActive = true };
        if (id.HasValue)
        {
            job = await schedules.GetByIdAsync(id.Value);
            if (job is null) return NotFound();
        }

        // Only copy editable fields. Keep the original ID, date and pause state.
        job.JobName = input.JobName.Trim();
        job.JobGroup = input.JobGroup.Trim();
        job.Description = input.Description ?? "";
        job.NumberOfThreads = input.NumberOfThreads;
        job.TriggerName = input.TriggerName.Trim();
        job.TriggerType = input.TriggerType;
        job.CronTriggerExpression = input.CronTriggerExpression ?? "";
        job.IsCancelled = input.IsCancelled;
        if (id.HasValue) await schedules.UpdateAsync(job);
        else await schedules.AddAsync(job);
        await jobs.SyncAsync(job);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Change(int id, string command)
    {
        var job = await schedules.GetByIdAsync(id);
        if (job is null) return NotFound();
        if (command == "run")
        {
            if (!job.IsActive || job.IsCancelled) return BadRequest();
            await jobs.RunAsync(job);
            await RecordAction(job, "Run requested");
            return RedirectToAction("Index", "JobRunLog");
        }

        if (command == "resume" && !jobs.IsValid(job)) return BadRequest();
        switch (command)
        {
            case "pause": job.IsActive = false; break;
            case "stop": job.IsCancelled = true; break;
            case "resume": job.IsActive = true; job.IsCancelled = false; break;
            default: return BadRequest();
        }
        await schedules.UpdateAsync(job);
        await jobs.SyncAsync(job);
        await RecordAction(job, command);
        return RedirectToAction(nameof(Index));
    }

    private async Task RecordAction(JobSchedule job, string action)
    {
        // Only the SQL version keeps a permanent history of button clicks.
        if (history is null) return;
        await history.AddAsync(new ExecutionLog
        {
            JobName = job.JobName,
            JobGroup = job.JobGroup,
            TriggerName = job.TriggerName,
            TriggerGroup = job.JobGroup,
            FireTimeUtc = DateTimeOffset.UtcNow,
            DateAddedUtc = DateTimeOffset.UtcNow,
            Result = action,
            IsSuccess = true
        });
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await schedules.GetByIdAsync(id) is null) return NotFound();
        await schedules.DeleteAsync(id);
        await jobs.RemoveAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
