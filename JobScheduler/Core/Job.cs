namespace JobScheduler.Core;

public class Job
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Duration { get; set; }
    public JobStatus Status { get; set; }
    public JobExecutor Executor { get; set; }
    public int RetryFailuresBeforeSuccess { get; set; }

    public Job(
        int id,
        string name,
        int duration,
        JobExecutor executor,
        int retryFailuresBeforeSuccess = 0,
        JobStatus? status = null)
    {
        Id = id;
        Name = name;
        Duration = duration;
        Status = status ?? JobStatus.Pending;
        Executor = executor;
        RetryFailuresBeforeSuccess = retryFailuresBeforeSuccess;
    }
}
