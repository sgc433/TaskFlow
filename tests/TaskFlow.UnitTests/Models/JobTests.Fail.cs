using TaskFlow.Core.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace TaskFlow.UnitTests.Models;

public partial class JobTests
{
    [Fact]
    public void Fail_WhenJobIsRunning_SetsFailedStatusAndErrorMessage()
    {
        var job = CreateRunningJob();
        const string errorMessage = "Input file was not found.";

        job.Fail(errorMessage, _timeProvider);

        Assert.Equal(JobStatus.Failed, job.Status);
        Assert.Equal(errorMessage, job.ErrorMessage);
    }
    
    [Fact]
    public void Fail_WhenJobIsRunning_SetsFinishedAtToCurrentTime()
    {
        var job = CreateRunningJob();
        _timeProvider.Advance(TimeSpan.FromSeconds(20));
        var expectedFinishTime = _timeProvider.GetUtcNow();

        job.Fail("Calculation failed.", _timeProvider);
        Assert.Equal(expectedFinishTime, job.FinishedAt);
    }
    
    [Fact]
    public void Fail_WhenJobIsRunning_DoesNotIncrementAttemptCount()
    {
        var job = CreateRunningJob();
        var initialAttemptCount = job.AttemptCount;

        job.Fail("Calculation failed.", _timeProvider);

        Assert.Equal(initialAttemptCount, job.AttemptCount);
    }
    
    [Fact]
    public void Fail_WithNullErrorMessage_ThrowsArgumentNullException()
    {
        var job = CreateRunningJob();

        Assert.Throws<ArgumentNullException>(() =>
            job.Fail(null!, _timeProvider));
    }
    
    [Fact]
    public void Fail_WithNullTimeProvider_ThrowsArgumentNullException()
    {
        var job = CreateRunningJob();

        Assert.Throws<ArgumentNullException>(() =>
            job.Fail("Calculation failed.", null!));
    }
}