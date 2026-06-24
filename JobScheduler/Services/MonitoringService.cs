using JobScheduler.Core;

namespace JobScheduler.Services;

public class MonitoringService
{
    public void Handle(object? sender, JobEventArgs e)
    {
        Console.WriteLine($"[Monitor] {e.EventName}: {e.Job.Name} ({e.Job.Status})");
    }
}
