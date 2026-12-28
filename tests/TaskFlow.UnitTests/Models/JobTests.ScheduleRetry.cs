using TaskFlow.Core.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace TaskFlow.UnitTests.Models;

public partial class JobTests
{
    [Fact]
    public void ScheduleRetry_WhenAttemptsRemaining_SetsPendingStatus()
    {
        var job = CreateFailedJob();
        var retryTime = _timeProvider.GetUtcNow().AddSeconds(10);
        
        job.ScheduleRetry(retryTime);
        
        Assert.Equal(JobStatus.Pending, job.Status);
        Assert.Equal(retryTime, job.ScheduledAt);
        
    }

    [Fact]
    public void ScheduleRetry_AfterFailure_ClearsPreviousExecutionDetails()
    {
        var job = CreateFailedJob();
        var retryTime = _timeProvider.GetUtcNow().AddMinutes(1);
        
        job.ScheduleRetry(retryTime);
        
        Assert.Null(job.StartedAt);
        Assert.Null(job.FinishedAt);
        Assert.Null(job.ErrorMessage);
        
    }
    
    [Fact]
    public void ScheduleRetry_AfterFailure_PreservesIdentityAndAttemptCount()
    {
        var job = CreateFailedJob();
        var originalId = job.Id;
        var originalCreatedAt = job.CreatedAt;
        var originalAttemptCount = job.AttemptCount;
        var originalMaxAttempts = job.MaxAttempts;

        _timeProvider.Advance(TimeSpan.FromMinutes(5));

        var retryTime = _timeProvider.GetUtcNow().AddSeconds(30);

        job.ScheduleRetry(retryTime);

        Assert.Equal(originalId, job.Id);
        Assert.Equal(originalCreatedAt, job.CreatedAt);
        Assert.Equal(originalAttemptCount, job.AttemptCount);
        Assert.Equal(originalMaxAttempts, job.MaxAttempts);
    }
    
    [Fact]
    public void ScheduleRetry_WithNonUtcTime_ConvertsToUtc()
    {
        var job = CreateFailedJob();
        var retryTime = new DateTimeOffset(
            2026, 1, 1, 16, 0, 0, TimeSpan.FromHours(3));
        var expectedUtc = new DateTimeOffset(
            2026, 1, 1, 13, 0, 0, TimeSpan.Zero);

        job.ScheduleRetry(retryTime);

        Assert.Equal(expectedUtc, job.ScheduledAt);
        Assert.Equal(TimeSpan.Zero, job.ScheduledAt.Offset);
    }
    
    [Fact]
    public void Start_BeforeRetryTime_ThrowsInvalidOperationException()
    {
        var job = CreateFailedJob();
        var retryTime = _timeProvider.GetUtcNow().AddSeconds(30);
        job.ScheduleRetry(retryTime);

        _timeProvider.Advance(TimeSpan.FromSeconds(29));

        Assert.Throws<InvalidOperationException>(() =>
            job.Start(_timeProvider));

        Assert.Equal(JobStatus.Pending, job.Status);
        Assert.Equal(1, job.AttemptCount);
        Assert.Null(job.StartedAt);
        Assert.Equal(retryTime, job.ScheduledAt);
    }

    [Fact]
    public void Job_AfterFailedAttempt_CanCompleteSuccessfully()
    {
        var job = CreateFailedJob();
        var retryTime = _timeProvider.GetUtcNow().AddSeconds(10);
        job.ScheduleRetry(retryTime);
        _timeProvider.Advance(TimeSpan.FromSeconds(10));
        
        job.Start(_timeProvider);
        _timeProvider.Advance(TimeSpan.FromSeconds(5));
        job.Complete(_timeProvider);
        
        Assert.Equal(JobStatus.Completed, job.Status);
        Assert.Equal(2, job.AttemptCount);
        Assert.Equal(retryTime, job.StartedAt);
        Assert.Equal(_timeProvider.GetUtcNow(), job.FinishedAt);
        Assert.Null(job.ErrorMessage);
    }
    
    [Fact]
    public void Job_AfterThreeFailedAttempts_CannotBeRetried()
    {
        var job = CreateJob(maxAttempts: 3);
        job.Start(_timeProvider);
        job.Fail("First error.", _timeProvider);
        job.ScheduleRetry(
            _timeProvider.GetUtcNow().AddSeconds(10));

        _timeProvider.Advance(TimeSpan.FromSeconds(10));

        job.Start(_timeProvider);
        job.Fail("Second error.", _timeProvider);
        job.ScheduleRetry(
            _timeProvider.GetUtcNow().AddSeconds(20));

        _timeProvider.Advance(TimeSpan.FromSeconds(20));

        job.Start(_timeProvider);
        job.Fail("Third error.", _timeProvider);

        Assert.Throws<InvalidOperationException>(() =>
            job.ScheduleRetry(
                _timeProvider.GetUtcNow().AddSeconds(30)));

        Assert.Equal(JobStatus.Failed, job.Status);
        Assert.Equal(3, job.AttemptCount);
        Assert.Equal(3, job.MaxAttempts);
        Assert.Equal("Third error.", job.ErrorMessage);
    }
    
}