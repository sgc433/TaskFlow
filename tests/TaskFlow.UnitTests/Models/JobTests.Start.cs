using TaskFlow.Core.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace TaskFlow.UnitTests.Models;

public partial class JobTests
{
    [Fact]
    public void Start_WhebJobIsPending_SetsRunningStatus()
    {
        var job = CreateJob();
        job.Start(_timeProvider);
        Assert.Equal(JobStatus.Running, job.Status);
    }

    [Fact]
    public void Start_WhenJobIsPending_IncrementsAttemptCount()
    {
        var job = CreateJob();
        job.Start(_timeProvider);
        Assert.Equal(1, job.AttemptCount);
    }

    [Fact]
    public void Start_WhenJobIsPending_SetsStartedAtToCurrentTime()
    {
        var job = CreateJob();
        _timeProvider.Advance(TimeSpan.FromMinutes(5));
        var expectedStartTime = _timeProvider.GetUtcNow();
        job.Start(_timeProvider);
        Assert.Equal(expectedStartTime, job.StartedAt);
        
    }

    [Fact]
    public void Start_BeforeScheduledTime_ThrowsInvalidOperationException()
    {
        var scheduledAt = _timeProvider
            .GetUtcNow()
            .AddMinutes(30);
        var job = CreateJob(scheduledAt: scheduledAt);
        _timeProvider.Advance(TimeSpan.FromMinutes(29));
        
        Assert.Throws<InvalidOperationException>(() =>
            job.Start(_timeProvider));
    }
    
    [Fact]
    public void Start_WithNullTimeProvider_ThrowsArgumentNullException()
    {
        var job = CreateJob();

        Assert.Throws<ArgumentNullException>(() =>
            job.Start(null!));
    }
}