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
}