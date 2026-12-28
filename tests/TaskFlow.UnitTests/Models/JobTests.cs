using Microsoft.Extensions.Time.Testing;
using TaskFlow.Core.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace TaskFlow.UnitTests.Models;

public class JobTests
{

    private readonly FakeTimeProvider _timeProvider = new(
        new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));
    
    [Fact]
    public void Constructor_WithValidArguments_SetsPendingStatus()
    {
        var job = new Job(
            "Calculation",
            "1000000",
            _timeProvider);
        
        Assert.Equal(JobStatus.Pending, job.Status);
    }

    [Fact]
    public void Constructor_WithValidArguments_GeneratesNonEmptyId()
    {
        var job = new Job(
            "Calculation",
            "1000000",
            _timeProvider);
        
        Assert.NotEqual(Guid.Empty, job.Id);
    }

    [Fact]
    public void Constructor_WithValidArguments_SetsTypeAndPayload()
    {
        const string type = "Calculation";
        const string payload = "1000000";
        
        var job = new Job(type, payload, _timeProvider);
        
        Assert.Equal(type, job.Type);
        Assert.Equal(payload, job.Payload);
        
    }

    [Fact]
    public void Constructor_WithWhitespaceAroundType_TrimsType()
    {
        const string type = " Calculation ";
        
        var job = new Job(
            type,
            "1000000",
            _timeProvider);
        
        Assert.Equal("Calculation", job.Type);
        
    }

    [Fact]
    public void Constructor_WithWhitespaceAroundPayload_PreservesPayload()
    {
        const string payload = " 1000000 ";

        var job = new Job(
            "Calculation",
            payload,
            _timeProvider);
        
        Assert.Equal(payload, job.Payload);
        
    }

    [Fact]
    public void Constructor_WithoutMaxAttempts_SetsDefaultAttemptValues()
    {
        var job = new Job(
            "Calculation",
            "1000000",
            _timeProvider);

        Assert.Equal(0, job.AttemptCount);
        Assert.Equal(3, job.MaxAttempts);
    }

    [Fact]
    public void Constructor_WithoutScheduledAt_SetsCurrentTime()
    {
        var now = _timeProvider.GetUtcNow();

        var job = new Job(
            "Calculation",
            "1000000",
            _timeProvider);
        
        Assert.Equal(now, job.CreatedAt);
        Assert.Equal(now, job.ScheduledAt);
    }
    
    [Fact]
    public void Constructor_WithSceduledAt_SetsScheduledTime()
    {
        var now = _timeProvider.GetUtcNow();
        var scheduledAt = now.AddMinutes(30);

        var job = new Job(
            "Calculation",
            "1000000",
            _timeProvider,
            scheduledAt: scheduledAt);
        
        Assert.Equal(now, job.CreatedAt);
        Assert.Equal(scheduledAt, job.ScheduledAt);
        
    }

    [Fact]
    public void Constructor_WithNonUtcScheduledAt_ConvertsToUtc()
    {
        var scheduledAt= new DateTimeOffset(
            2026,1,1,15,30,0, TimeSpan.FromHours(3));
        var expectedUtc = new DateTimeOffset(
            2026, 1, 1, 12, 30, 0, TimeSpan.Zero);
        
        var job = new Job(
            "Calculation",
            "1000000",
            _timeProvider,
            scheduledAt: scheduledAt);
        
        Assert.Equal(expectedUtc, job.ScheduledAt);
        Assert.Equal(TimeSpan.Zero, job.ScheduledAt.Offset);
        
    }

    [Fact]
    public void Constructor_WithValidArguments_HasNoExecutionDetails()
    {
        var job = new Job(
            "Calculation",
            "1000000",
            _timeProvider);
        
        Assert.Null(job.StartedAt);
        Assert.Null(job.FinishedAt);
        Assert.Null(job.ErrorMessage);
    }

    [Xunit.Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(100)]

    public void Constructor_WithValidMaxAttempts_SetsMaxAttempts(
        int maxAttempts)
    {
        var job = new Job(
            "Calculation",
            "1000000",
            _timeProvider,
            maxAttempts);
        
        Assert.Equal(maxAttempts, job.MaxAttempts);
    }

    [Xunit.Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("        ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void Constructor_WithWhitespaceType_ThrowsArgumentException(
        string type)
    {
        Assert.Throws<ArgumentException>(() => 
            new Job(type, "1000000", _timeProvider));
    }

    [Fact]
    public void Constructor_WithNullType_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Job(null!, "1000000", _timeProvider));
    }

    [Xunit.Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("        ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void Constructor_WithWhitespacePayload_ThrowsArgumentException(
        string payload)
    {
        Assert.Throws<ArgumentException>(() =>
            new Job("Calculation", payload, _timeProvider));
    }

    [Fact]
    public void Constructor_WithNullPayload_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Job("Calculation", null!, _timeProvider));
    }
    
    [Fact]
    public void Constructor_WithNullTimeProvider_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Job("Calculation", "1000000", null!));
    }

    [Xunit.Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    [InlineData(int.MinValue)]
    public void Constructor_WithInvalidMaxAttempts_ThrowsArgumentOutOfRangeException(
        int maxAttempts)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Job(
                "Calculation",
                "1000000",
                _timeProvider,
                maxAttempts));
        Assert.Equal("maxAttempts", exception.ParamName);
        Assert.Equal(maxAttempts, exception.ActualValue);
        
    }

    [Fact]
    public void Constructor_WhenCreatingTwoJobs_GeneratesDifferentIds()
    {
        const string payload = "1000000";
        const string type = "Calculation";
        
        var job1 = new Job(
            type,
            payload,
            _timeProvider);
        
        var job2 = new Job(
            type,
            payload,
            _timeProvider);
        
        Assert.NotEqual(job1.Id, job2.Id);
    }
    
    
}