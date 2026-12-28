namespace TaskFlow.Core.Models;

public class Job
{
    public Guid Id { get; private set; }
    public string Type { get;  private set; }
    public string Payload { get;  private set; }
    public JobStatus Status { get;  private set; }
    public int AttemptCount { get;  private set; }
    public int MaxAttempts { get;  private set; }
    public DateTimeOffset CreatedAt { get;  private set; }
    public DateTimeOffset ScheduledAt { get;  private set; }
    public DateTimeOffset? StartedAt { get;  private set; }
    public DateTimeOffset? FinishedAt { get;  private set; }
    public string? ErrorMessage { get;  private set; }
    
    public Job(
        string type,
        string payload,
        TimeProvider timeProvider,
        int maxAttempts = 3,
        DateTimeOffset? scheduledAt = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        ArgumentNullException.ThrowIfNull(timeProvider);

        if (maxAttempts < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxAttempts),
                maxAttempts,
                "The maximum number of attempts must be greater than or equal to 1");
        }
        
        var now = timeProvider.GetUtcNow();
        Id = Guid.NewGuid();
        Type = type.Trim();
        Payload = payload;
        Status = JobStatus.Pending;
        AttemptCount = 0;
        MaxAttempts = maxAttempts;
        CreatedAt = now;
        ScheduledAt = scheduledAt?.ToUniversalTime() ?? now;
      
    }

    public void Start(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        EnsureStatus(JobStatus.Pending);
        EnsureAttemptsRemaining();
        
        var now = timeProvider.GetUtcNow();

        if (now < ScheduledAt)
        {
            throw new InvalidOperationException(
                "The scheduled execution time has not been reached");
        }
        
        Status = JobStatus.Running;
        AttemptCount++;
        StartedAt = now;
    }

    public void Complete(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        EnsureStatus(JobStatus.Running);
        
        var now = timeProvider.GetUtcNow();
        
        Status = JobStatus.Completed;
        FinishedAt = now;
    }

    public void Fail(string errorMessage, TimeProvider timeProvider)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        ArgumentNullException.ThrowIfNull(timeProvider);

        EnsureStatus(JobStatus.Running);
        
        var now = timeProvider.GetUtcNow();
        
        Status = JobStatus.Failed;
        FinishedAt = now;
        ErrorMessage = errorMessage;
    }

    public void Cancel(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        if (Status is not (JobStatus.Pending or JobStatus.Running))
        {
            throw new InvalidOperationException(
                $"Cannot cancel a job with status {Status}");
        }
        
        var now = timeProvider.GetUtcNow();
        Status = JobStatus.Cancelled;
        FinishedAt = now;
    }

    public void ScheduleRetry(DateTimeOffset scheduledAt)
    {
        EnsureStatus(JobStatus.Failed);
        EnsureAttemptsRemaining();

        Status = JobStatus.Pending;
        ScheduledAt = scheduledAt.ToUniversalTime();
        StartedAt = null;
        FinishedAt = null;
        ErrorMessage = null;
    }

    private void EnsureAttemptsRemaining()
    {
        if (AttemptCount >= MaxAttempts)
        {
            throw new InvalidOperationException(
                "Maximum number of attempts has been reached");
        }
    }

    private void EnsureStatus(JobStatus status)
    {
        if (Status != status)
        {
            throw new InvalidOperationException(
                $"Expected job statis {status} but actual status is {Status}");
        }
    }
}