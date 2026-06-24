using JobScheduler.Core;

namespace JobScheduler.Executors;

public static class Executors
{
    private static void SimulateWork(int duration)
    {
        int iterations = Math.Max(1_000, duration * 2_000);
        double value = 0;
        for (int i = 0; i < iterations; i++)
        {
            value += Math.Sqrt((i % 100) + 1);
        }

        if (value < 0)
        {
            Console.WriteLine(value);
        }
    }

    private static void SimulateWork2(int duration)
    {
        Thread.Sleep(duration);
    }

    public static void FastExecutor(Job job)
    {
        SimulateWork2(Math.Max(50, job.Duration / 2));
        if (job.Name.Contains("fail-fast", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Fast executor failed intentionally.");
        }
    }

    public static void SafeExecutor(Job job)
    {
        try
        {
            SimulateWork2(job.Duration);
            if (job.Name.Contains("fail-safe", StringComparison.OrdinalIgnoreCase))
            {
                throw new ApplicationException("Safe executor hit a controlled failure.");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"SafeExecutor wrapped error for job '{job.Name}'.", ex);
        }
    }

    public static void RetryExecutor(Job job)
    {
        int maxAttempts = 3;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                SimulateWork2(Math.Max(50, job.Duration / 3));

                if (job.Name.Contains("fail-retry", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception($"Retry attempt {attempt} failed intentionally.");
                }

                if (attempt <= job.RetryFailuresBeforeSuccess)
                {
                    throw new Exception($"Retry attempt {attempt} failed (transient).");
                }

                return;
            }
            catch
            {
                if (attempt == maxAttempts)
                {
                    throw;
                }
            }
        }
    }
}
