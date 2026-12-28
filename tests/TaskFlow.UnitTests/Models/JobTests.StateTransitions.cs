using TaskFlow.Core.Models;
using Xunit;
using Assert = Xunit.Assert;

namespace TaskFlow.UnitTests.Models;

public partial class JobTests
{
    public static TheoryData<JobStatus, JobOperation> InvalidTransitions =>
        new()
        {
            // Pending
            { JobStatus.Pending, JobOperation.Complete },
            { JobStatus.Pending, JobOperation.Fail },
            { JobStatus.Pending, JobOperation.ScheduleRetry },

            // Running
            { JobStatus.Running, JobOperation.Start },
            { JobStatus.Running, JobOperation.ScheduleRetry },

            // Completed
            { JobStatus.Completed, JobOperation.Start },
            { JobStatus.Completed, JobOperation.Complete },
            { JobStatus.Completed, JobOperation.Fail },
            { JobStatus.Completed, JobOperation.Cancel },
            { JobStatus.Completed, JobOperation.ScheduleRetry },

            // Failed
            { JobStatus.Failed, JobOperation.Start },
            { JobStatus.Failed, JobOperation.Complete },
            { JobStatus.Failed, JobOperation.Fail },
            { JobStatus.Failed, JobOperation.Cancel },

            // Cancelled
            { JobStatus.Cancelled, JobOperation.Start },
            { JobStatus.Cancelled, JobOperation.Complete },
            { JobStatus.Cancelled, JobOperation.Fail },
            { JobStatus.Cancelled, JobOperation.Cancel },
            { JobStatus.Cancelled, JobOperation.ScheduleRetry }
        };

    [Xunit.Theory]
    [MemberData(nameof(InvalidTransitions))]
    public void InvalidTransition_ThrowsIndalidOperationException(
        JobStatus initialStatus,
        JobOperation operation)
    {
        var job = CreateJobInState(initialStatus);
        var originalState = CaptureState(job);
        var action = CreateOperation(job, operation);
        
        _timeProvider.Advance(TimeSpan.FromMinutes(1));
        
        Assert.Throws<InvalidOperationException>(action);
        Assert.Equal(originalState, CaptureState(job));
        
    }
    
    
    private Job CreateJobInState(JobStatus status)
    {
        var job = CreateJob();

        switch (status)
        {
            case JobStatus.Pending:
                break;
            
            case JobStatus.Running:
                job.Start(_timeProvider);
                break;
            
            case JobStatus.Completed:
                job.Start(_timeProvider);
                job.Complete(_timeProvider);
                break;

            case JobStatus.Failed:
                job.Start(_timeProvider);
                job.Fail("Test execution error.", _timeProvider);
                break;

            case JobStatus.Cancelled:
                job.Cancel(_timeProvider);
                break;

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(status),
                    status,
                    "Unknown job status");
        }

        return job;
    }

    private Action CreateOperation(Job job, JobOperation operation)
    {
        return operation switch
        {
            JobOperation.Start =>
                () => job.Start(_timeProvider),

            JobOperation.Complete =>
                () => job.Complete(_timeProvider),

            JobOperation.Fail =>
                () => job.Fail("Test execution error.", _timeProvider),

            JobOperation.Cancel =>
                () => job.Cancel(_timeProvider),

            JobOperation.ScheduleRetry =>
                () => job.ScheduleRetry(
                    _timeProvider.GetUtcNow().AddMinutes(1)),

            _ => throw new ArgumentOutOfRangeException(
                nameof(operation),
                operation,
                "Unknown job operation")
        };
    }

    private static (
        Guid Id,
        string Type,
        string Payload,
        JobStatus Status,
        int AttemptCount,
        int MaxAttempts,
        DateTimeOffset CreatedAt,
        DateTimeOffset ScheduledAt,
        DateTimeOffset? StartedAt,
        DateTimeOffset? FinishedAt,
        string? ErrorMessage
        ) CaptureState(Job job)
    {
        return (
            job.Id,
            job.Type,
            job.Payload,
            job.Status,
            job.AttemptCount,
            job.MaxAttempts,
            job.CreatedAt,
            job.ScheduledAt,
            job.StartedAt,
            job.FinishedAt,
            job.ErrorMessage
        );
    }
    
    
    public enum JobOperation
    {
        Start,
        Complete,
        Fail,
        Cancel,
        ScheduleRetry
    }
}