using SyncVault.Domain.FolderSubscription;
using SyncVault.Domain.SyncFolder;

namespace SyncVault.Application.SyncFolders;

public class SyncFolderService
{
    private readonly ISyncFolderRepository _syncFolderRepository;
    private readonly IFolderSubscriptionRepository _subscriptionRepository;

    public SyncFolderService(
        ISyncFolderRepository syncFolderRepository,
        IFolderSubscriptionRepository subscriptionRepository)
    {
        _syncFolderRepository = syncFolderRepository;
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<SyncFolder> CreateFolderAsync(
        Guid userId,
        string name,
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        // Check if the user already has a folder registered at this path
        if (await _syncFolderRepository.ExistsByPathAsync(userId, relativePath, cancellationToken))
        {
            throw new InvalidOperationException($"A sync folder already exists at path '{relativePath}'.");
        }

        var folder = SyncFolder.Create(userId, name, relativePath);

        await _syncFolderRepository.AddAsync(folder, cancellationToken);

        return folder;
    }

    public async Task<FolderSubscription> SubscribeDeviceAsync(
        Guid userId,
        Guid deviceId,
        Guid syncFolderId,
        string localPath,
        CancellationToken cancellationToken = default)
    {
        // 1. Verify the folder exists and belongs to the requesting user
        var folder = await _syncFolderRepository.GetByIdAsync(syncFolderId, cancellationToken);
        if (folder == null || folder.UserId != userId)
        {
            throw new KeyNotFoundException("Sync folder not found or access denied.");
        }

        // 2. Check if a subscription already exists for this device and folder
        var existingSubscription = await _subscriptionRepository.GetByDeviceAndFolderAsync(
            deviceId,
            syncFolderId,
            cancellationToken);

        if (existingSubscription != null)
        {
            // Idempotent behavior: update the local path and re-enable sync if paused
            existingSubscription.UpdateLocalPath(localPath);
            existingSubscription.EnableSync();

            await _subscriptionRepository.UpdateAsync(existingSubscription, cancellationToken);
            return existingSubscription;
        }

        // 3. Create a new subscription linking the Device and SyncFolder
        var subscription = FolderSubscription.Create(userId, deviceId, syncFolderId, localPath);

        await _subscriptionRepository.AddAsync(subscription, cancellationToken);

        return subscription;
    }

    public async Task UnsubscribeDeviceAsync(
        Guid userId,
        Guid subscriptionId,
        CancellationToken cancellationToken = default)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId, cancellationToken);

        if (subscription == null || subscription.UserId != userId)
        {
            throw new KeyNotFoundException("Subscription not found or access denied.");
        }

        await _subscriptionRepository.DeleteAsync(subscriptionId, cancellationToken);
    }

    public async Task<IReadOnlyList<SyncFolder>> GetUserFoldersAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _syncFolderRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public record DeviceFolderSubscriptionDto(
        Guid Id,
        Guid SyncFolderId,
        string FolderName,
        string FolderRelativePath,
        string LocalPath,
        bool IsSyncEnabled,
        DateTime SubscribedAt);

    public async Task<IReadOnlyList<DeviceFolderSubscriptionDto>> GetDeviceSubscriptionsAsync(
        Guid deviceId,
        CancellationToken cancellationToken = default)
    {
        var subscriptions = await _subscriptionRepository.GetByDeviceIdAsync(deviceId, cancellationToken);
        var subscriptionDtos = new List<DeviceFolderSubscriptionDto>();

        foreach (var subscription in subscriptions)
        {
            var folder = await _syncFolderRepository.GetByIdAsync(subscription.SyncFolderId, cancellationToken);
            if (folder == null)
            {
                continue;
            }

            subscriptionDtos.Add(new DeviceFolderSubscriptionDto(
                subscription.Id,
                subscription.SyncFolderId,
                folder.Name,
                folder.RelativePath,
                subscription.LocalPath,
                subscription.IsSyncEnabled,
                subscription.SubscribedAt));
        }

        return subscriptionDtos;
    }
}
