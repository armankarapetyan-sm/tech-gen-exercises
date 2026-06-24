using JobScheduler.Core;

namespace JobScheduler.Services;

public class StatisticsService
{
    public int Started { get; private set; }
    public int Completed { get; private set; }
    public int Failed { get; private set; }

    public void Handle(object? sender, JobEventArgs e)
    {
        if (e.EventName == "JobStarted") Started++;
        if (e.EventName == "JobCompleted") Completed++;
        if (e.EventName == "JobFailed") Failed++;
    }

    public void Print()
    {
        Console.WriteLine();
        Console.WriteLine("=== Statistics Service ===");
        Console.WriteLine($"Started:   {Started}");
        Console.WriteLine($"Completed: {Completed}");
        Console.WriteLine($"Failed:    {Failed}");
    }
}
