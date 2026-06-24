using System.Collections;
using JobScheduler.Core;

namespace JobScheduler.Collections;

public class JobQueue : IEnumerable
{
    private Job[] _jobs;
    private int _count;

    public JobQueue(int initialCapacity = 4)
    {
        if (initialCapacity <= 0)
        {
            initialCapacity = 4;
        }

        _jobs = new Job[initialCapacity];
        _count = 0;
    }

    public void Enqueue(Job job)
    {
        if (_count == _jobs.Length)
        {
            Resize();
        }

        _jobs[_count] = job;
        _count++;
    }

    private void Resize()
    {
        int newSize = _jobs.Length * 2;
        Array.Resize(ref _jobs, newSize);
    }

    public IEnumerator GetEnumerator()
    {
        return new JobQueueEnumerator(_jobs, _count);
    }
}
