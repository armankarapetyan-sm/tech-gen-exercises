using JobScheduler.Collections;
using JobScheduler.Core;

namespace JobScheduler.Scheduling;

public class Scheduler
{
    private readonly JobQueue _jobQueue;
    public event EventHandler<JobEventArgs>? JobStateChanged;

    public Scheduler(JobQueue jobQueue)
    {
        _jobQueue = jobQueue;
    }

    public void ExecuteAll()
    {
        foreach (Job job in _jobQueue)
        {
            job.Status = JobStatus.Running;
            OnJobStateChanged(job, "JobStarted");

            try
            {
                job.Executor(job);
                job.Status = JobStatus.Completed;
                OnJobStateChanged(job, "JobCompleted");
            }
            catch (Exception ex)
            {
                job.Status = JobStatus.Failed;
                OnJobStateChanged(job, "JobFailed", ex);
            }
            finally
            {
                Console.WriteLine($"[Scheduler] Finished job {job.Id} with status: {job.Status}");
            }
        }
    }

    private void OnJobStateChanged(Job job, string eventName, Exception? error = null)
    {
        JobStateChanged?.Invoke(this, new JobEventArgs(job, eventName, error));
    }
}
