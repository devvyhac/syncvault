namespace SyncVault.Domain.FolderSubscription;

public interface IFolderSubscriptionRepository
{
    Task<FolderSubscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FolderSubscription>> GetByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FolderSubscription>> GetBySyncFolderIdAsync(Guid syncFolderId, CancellationToken cancellationToken = default);
    Task<FolderSubscription?> GetByDeviceAndFolderAsync(Guid deviceId, Guid syncFolderId, CancellationToken cancellationToken = default);
    Task AddAsync(FolderSubscription subscription, CancellationToken cancellationToken = default);
    Task UpdateAsync(FolderSubscription subscription, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
