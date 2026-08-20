namespace SyncVault.Domain.SyncJob;

public enum SyncJobStatus
{
    Pending,
    InProgress,
    Completed,
    Failed
}

public class SyncJob
{
    public Guid Id { get; private set; }
    public Guid DeviceId { get; private set; }
    public Guid FileRecordId { get; private set; }
    public string JobType { get; private set; } = string.Empty; // e.g., "Upload", "Download"
    public SyncJobStatus Status { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private SyncJob() { }

    public static SyncJob Create(Guid deviceId, Guid fileRecordId, string jobType)
    {
        if (deviceId == Guid.Empty)
            throw new ArgumentException("Device ID cannot be empty.", nameof(deviceId));

        if (fileRecordId == Guid.Empty)
            throw new ArgumentException("File record ID cannot be empty.", nameof(fileRecordId));

        if (string.IsNullOrWhiteSpace(jobType))
            throw new ArgumentException("Job type is required.", nameof(jobType));

        return new SyncJob
        {
            Id = Guid.NewGuid(),
            DeviceId = deviceId,
            FileRecordId = fileRecordId,
            JobType = jobType.Trim(),
            Status = SyncJobStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkInProgress()
    {
        Status = SyncJobStatus.InProgress;
    }

    public void MarkCompleted()
    {
        Status = SyncJobStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void MarkFailed(string errorMessage)
    {
        Status = SyncJobStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }
}
