using System.Collections;
using JobScheduler.Core;

namespace JobScheduler.Collections;

public class JobQueueEnumerator : IEnumerator
{
    private readonly Job[] _jobs;
    private readonly int _count;
    private int _index = -1;
    private Job? _current;

    public JobQueueEnumerator(Job[] jobs, int count)
    {
        _jobs = jobs;
        _count = count;
    }

    public object Current
    {
        get
        {
            if (_current == null)
            {
                throw new InvalidOperationException("Enumerator is not on a valid item.");
            }

            return _current;
        }
    }

    public bool MoveNext()
    {
        while (++_index < _count)
        {
            Job job = _jobs[_index];
            if (job.Status == JobStatus.Pending)
            {
                _current = job;
                return true;
            }
        }

        _current = null;
        return false;
    }

    public void Reset()
    {
        _index = -1;
        _current = null;
    }
}
