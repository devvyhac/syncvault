namespace SyncVault.Domain.FolderSubscription;

public class FolderSubscription
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid DeviceId { get; private set; }
    public Guid SyncFolderId { get; private set; }
    public string LocalPath { get; private set; } = string.Empty;
    public bool IsSyncEnabled { get; private set; }
    public DateTime SubscribedAt { get; private set; }

    private FolderSubscription() { }

    public static FolderSubscription Create(Guid userId, Guid deviceId, Guid syncFolderId, string localPath)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        if (deviceId == Guid.Empty)
            throw new ArgumentException("Device ID cannot be empty.", nameof(deviceId));

        if (syncFolderId == Guid.Empty)
            throw new ArgumentException("Sync folder ID cannot be empty.", nameof(syncFolderId));

        if (string.IsNullOrWhiteSpace(localPath))
            throw new ArgumentException("Local path is required.", nameof(localPath));

        return new FolderSubscription
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            DeviceId = deviceId,
            SyncFolderId = syncFolderId,
            LocalPath = localPath.Trim(),
            IsSyncEnabled = true,
            SubscribedAt = DateTime.UtcNow
        };
    }

    public void UpdateLocalPath(string newLocalPath)
    {
        if (string.IsNullOrWhiteSpace(newLocalPath))
            throw new ArgumentException("Local path cannot be empty.", nameof(newLocalPath));

        LocalPath = newLocalPath.Trim();
    }

    public void EnableSync()
    {
        IsSyncEnabled = true;
    }

    public void DisableSync()
    {
        IsSyncEnabled = false;
    }
}
