using TaskFlow.Core.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace TaskFlow.UnitTests.Models;

public partial class JobTests
{
    [Fact]
    public void Cancel_WhenJobIsPending_CancelsWithoutStarting()
    {
        var job = CreateJob();
        _timeProvider.Advance(TimeSpan.FromMinutes(2));
        var cancellationTime = _timeProvider.GetUtcNow();

        job.Cancel(_timeProvider);

        Assert.Equal(JobStatus.Cancelled, job.Status);
        Assert.Equal(cancellationTime, job.FinishedAt);
        Assert.Null(job.StartedAt);
        Assert.Equal(0, job.AttemptCount);
        Assert.Null(job.ErrorMessage);
    }
    
    [Fact]
    public void Cancel_WhenJobIsRunning_PreservesStartDetails()
    {
        var job = CreateRunningJob();
        var startedAt = job.StartedAt;
        _timeProvider.Advance(TimeSpan.FromSeconds(30));
        var cancellationTime = _timeProvider.GetUtcNow();
        job.Cancel(_timeProvider);

        Assert.Equal(JobStatus.Cancelled, job.Status);
        Assert.Equal(cancellationTime, job.FinishedAt);
        Assert.Equal(startedAt, job.StartedAt);
        Assert.Equal(1, job.AttemptCount);
        Assert.Null(job.ErrorMessage);
    }
    
    [Fact]
    public void Cancel_WithNullTimeProvider_ThrowsArgumentNullException()
    {
        var job = CreateJob();
        
        Assert.Throws<ArgumentNullException>(() =>
            job.Cancel(null!));
    }
}