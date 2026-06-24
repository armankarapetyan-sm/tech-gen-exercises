using JobScheduler.Core;

namespace JobScheduler.Services;

public class LoggerService
{
    public void Handle(object? sender, JobEventArgs e)
    {
        string message = $"[Logger {DateTime.Now:HH:mm:ss}] {e.EventName} - {e.Job.Id}:{e.Job.Name}";
        if (e.Error != null)
        {
            message += $" | Error: {e.Error.Message}";
        }

        Console.WriteLine(message);
    }
}
