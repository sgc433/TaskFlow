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
        StartedAt = scheduledAt?.ToUniversalTime() ?? now;
      
    }

    public void Start(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        if (Status != JobStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Cannot start a job with status {Status}");
        }

        if (AttemptCount >= MaxAttempts)
        {
            throw new InvalidOperationException(
                "Maximum number of attempts has been reached");
        }
        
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

}