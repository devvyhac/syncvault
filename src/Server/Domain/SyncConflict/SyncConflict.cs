namespace SyncVault.Domain.SyncConflict;

public enum ConflictResolutionStrategy
{
    Unresolved,
    KeepServerVersion,
    KeepClientVersion,
    KeepBothAsCopies
}

public class SyncConflict
{
    public Guid Id { get; private set; }
    public Guid FileRecordId { get; private set; }
    public Guid ClientDeviceId { get; private set; }
    public string ServerFileHash { get; private set; } = string.Empty;
    public string ClientFileHash { get; private set; } = string.Empty;
    public ConflictResolutionStrategy Resolution { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ResolvedAt { get; private set; }

    private SyncConflict() { }

    public static SyncConflict Create(Guid fileRecordId, Guid clientDeviceId, string serverFileHash, string clientFileHash)
    {
        if (fileRecordId == Guid.Empty)
            throw new ArgumentException("File record ID cannot be empty.", nameof(fileRecordId));

        if (clientDeviceId == Guid.Empty)
            throw new ArgumentException("Client device ID cannot be empty.", nameof(clientDeviceId));

        if (string.IsNullOrWhiteSpace(serverFileHash))
            throw new ArgumentException("Server file hash is required.", nameof(serverFileHash));

        if (string.IsNullOrWhiteSpace(clientFileHash))
            throw new ArgumentException("Client file hash is required.", nameof(clientFileHash));

        return new SyncConflict
        {
            Id = Guid.NewGuid(),
            FileRecordId = fileRecordId,
            ClientDeviceId = clientDeviceId,
            ServerFileHash = serverFileHash.Trim(),
            ClientFileHash = clientFileHash.Trim(),
            Resolution = ConflictResolutionStrategy.Unresolved,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Resolve(ConflictResolutionStrategy strategy)
    {
        if (strategy == ConflictResolutionStrategy.Unresolved)
            throw new ArgumentException("Cannot resolve a conflict with 'Unresolved' strategy.", nameof(strategy));

        Resolution = strategy;
        ResolvedAt = DateTime.UtcNow;
    }
}
