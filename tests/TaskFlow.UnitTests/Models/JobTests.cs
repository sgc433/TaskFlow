using Microsoft.Extensions.Time.Testing;
using TaskFlow.Core.Models;


namespace TaskFlow.UnitTests.Models;

public partial class JobTests
{

    private readonly FakeTimeProvider _timeProvider = new(
        new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));
    
    private Job CreateJob(
        int maxAttempts = 3,
        DateTimeOffset? scheduledAt = null)
    {
        return new Job(
            "Calculation",
            "1000000",
            _timeProvider,
            maxAttempts,
            scheduledAt);
    }

    private Job CreateRunningJob(int maxAttempts = 3)
    {
        var job = CreateJob(maxAttempts);
        job.Start(_timeProvider);
        return job;
    }
    
    private Job CreateFailedJob(int maxAttempts = 3)
    {
        var job = CreateRunningJob(maxAttempts);
        job.Fail("Test execution error", _timeProvider);

        return job;
    }
    
}