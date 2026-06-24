using JobScheduler.Collections;
using JobScheduler.Core;
using JobScheduler.Scheduling;
using JobScheduler.Services;

namespace JobScheduler;

public class Program
{
    public static void Main(string[] args)
    {
        JobQueue queue = new();
        queue.Enqueue(new Job(1, "Data Import", 200, Executors.Executors.FastExecutor));
        queue.Enqueue(new Job(2, "Generate Report fail-safe", 150, Executors.Executors.SafeExecutor));
        queue.Enqueue(new Job(3, "Send Emails", 180, Executors.Executors.RetryExecutor));
        queue.Enqueue(new Job(4, "Cleanup fail-retry", 150, Executors.Executors.RetryExecutor));
        queue.Enqueue(new Job(5, "Cache Refresh", 120, Executors.Executors.FastExecutor));
        queue.Enqueue(new Job(6, "Sync CRM transient", 150, Executors.Executors.RetryExecutor, retryFailuresBeforeSuccess: 2));

        Scheduler scheduler = new(queue);
        MonitoringService monitor = new();
        StatisticsService stats = new();
        LoggerService logger = new();

        scheduler.JobStateChanged += monitor.Handle;
        scheduler.JobStateChanged += stats.Handle;
        scheduler.JobStateChanged += logger.Handle;

        int completedByClosure = 0;
        scheduler.JobStateChanged += (sender, e) =>
        {
            if (e.EventName == "JobCompleted")
            {
                completedByClosure++;
            }
        };

        scheduler.ExecuteAll();

        stats.Print();
        Console.WriteLine($"Completed count from closure: {completedByClosure}");
    }
}