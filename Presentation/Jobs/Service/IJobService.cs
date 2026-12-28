using Core.Entities;

namespace Presentation.Jobs.Service;

public interface IJobService
{
    Task<Dictionary<int, DateTimeOffset>> RunningJobsAsync();
    bool IsValid(JobSchedule schedule);
    Task SyncAsync(JobSchedule schedule);
    Task RemoveAsync(int id);
    Task RunAsync(JobSchedule schedule);
}
