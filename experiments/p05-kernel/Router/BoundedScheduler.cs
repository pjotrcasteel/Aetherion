namespace Aetherion.Experiments.Kernel.Router;

// Disposable single-threaded cohort scheduler. Each admitted workload has at most one
// earlier dependency; a sealed cohort prevents starvation by later arrivals.
public sealed class BoundedScheduler
{
    private readonly Job[] jobs;
    private int count;
    private int completed;
    private bool sealedCohort;
    private bool running;
    private bool faulted;

    public BoundedScheduler(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        jobs = new Job[capacity];
    }

    public int Pending => count - completed;

    // Admission order is the deterministic tie-breaker. False means caller retains
    // responsibility for retrying the unaccepted work; nothing is silently discarded.
    public bool TryEnqueue(int priority, int dependsOn, Action execute)
    {
        EnsureActive();
        ArgumentNullException.ThrowIfNull(execute);
        if (dependsOn < -1 || dependsOn >= count)
            throw new InvalidOperationException("Dependency must refer to an earlier admitted job.");
        if (sealedCohort || count == jobs.Length)
            return false;

        jobs[count++] = new Job(priority, dependsOn, execute, false);
        return true;
    }

    public int Run(int budget)
    {
        EnsureActive();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(budget);
        sealedCohort = true;
        running = true;
        int executed = 0;
        try
        {
            while (executed < budget && Pending > 0)
            {
                int next = -1;
                for (int i = 0; i < count; i++)
                {
                    var job = jobs[i];
                    if (job.Done || (job.DependsOn >= 0 && !jobs[job.DependsOn].Done))
                        continue;
                    if (next < 0 || job.Priority > jobs[next].Priority)
                        next = i;
                }

                if (next < 0)
                    throw new InvalidOperationException("No eligible job.");
                jobs[next].Execute();
                jobs[next] = jobs[next] with { Done = true };
                completed++;
                executed++;
            }
            return executed;
        }
        catch
        {
            // A callback may have committed; never retry implicitly.
            faulted = true;
            throw;
        }
        finally
        {
            running = false;
        }
    }

    public void Reset()
    {
        EnsureActive();
        if (Pending != 0)
            throw new InvalidOperationException("Cannot discard accepted work.");
        Array.Clear(jobs, 0, count);
        count = completed = 0;
        sealedCohort = false;
    }

    private void EnsureActive()
    {
        if (running || faulted)
            throw new InvalidOperationException("Scheduler is running or faulted.");
    }

    private readonly record struct Job(int Priority, int DependsOn, Action Execute, bool Done);
}
