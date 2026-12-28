using TaskFlow.Core.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace TaskFlow.UnitTests.Models;

public partial class JobTests
{
    [Fact]
    public void Complete_WhenJobIsRunning_SetsCompletedStatus()
    {
        var job = CreateRunningJob();
        
        job.Complete(_timeProvider);
        
        Assert.Equal(JobStatus.Completed, job.Status);
        Assert.Null(job.ErrorMessage);
    }
    
    [Fact]
    public void Complete_WhenJobIsRunning_SetsFinishedAtToCurrentTime()
    {
        var job = CreateRunningJob();
        _timeProvider.Advance(TimeSpan.FromSeconds(15));
        var expectedFinishTime = _timeProvider.GetUtcNow();

        job.Complete(_timeProvider);

        Assert.Equal(expectedFinishTime, job.FinishedAt);
    }
    
    [Fact]
    public void Complete_WhenJobIsRunning_PreservesExecutionDetails()
    {
        var job = CreateRunningJob();
        var startedAt = job.StartedAt;
        var attemptCount = job.AttemptCount;

        _timeProvider.Advance(TimeSpan.FromMinutes(2));

        job.Complete(_timeProvider);

        Assert.Equal(startedAt, job.StartedAt);
        Assert.Equal(attemptCount, job.AttemptCount);
    }
    
    [Fact]
    public void Complete_WithNullTimeProvider_ThrowsArgumentNullException()
    {
        var job = CreateRunningJob();

        Assert.Throws<ArgumentNullException>(() =>
            job.Complete(null!));
    }

    
    
}