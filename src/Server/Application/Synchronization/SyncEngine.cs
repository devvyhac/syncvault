using SyncVault.Domain.FileRecord;
using SyncVault.Domain.FolderSubscription;
using SyncVault.Domain.SyncConflict;
using SyncVault.Domain.SyncJob;

namespace SyncVault.Application.Synchronization;

public class SyncEngine
{
    private readonly IFileRecordRepository _fileRecordRepository;
    private readonly IFolderSubscriptionRepository _subscriptionRepository;
    private readonly ISyncJobRepository _syncJobRepository;
    private readonly ISyncConflictRepository _conflictRepository;

    public SyncEngine(
        IFileRecordRepository fileRecordRepository,
        IFolderSubscriptionRepository subscriptionRepository,
        ISyncJobRepository syncJobRepository,
        ISyncConflictRepository conflictRepository)
    {
        _fileRecordRepository = fileRecordRepository;
        _subscriptionRepository = subscriptionRepository;
        _syncJobRepository = syncJobRepository;
        _conflictRepository = conflictRepository;
    }

    public async Task ProcessIncomingFileChangeAsync(
        Guid clientDeviceId,
        Guid fileRecordId,
        string parentHash,
        string newHash,
        long sizeInBytes,
        CancellationToken cancellationToken = default)
    {
        var fileRecord = await _fileRecordRepository.GetByIdAsync(fileRecordId, cancellationToken);
        if (fileRecord == null)
        {
            throw new KeyNotFoundException($"FileRecord with ID '{fileRecordId}' was not found.");
        }

        // Conflict Detection: Client edited from a hash that is different from current server state
        if (!string.IsNullOrEmpty(fileRecord.FileHash) && fileRecord.FileHash != parentHash)
        {
            var conflict = SyncConflict.Create(
                fileRecordId,
                clientDeviceId,
                serverFileHash: fileRecord.FileHash,
                clientFileHash: newHash);

            await _conflictRepository.AddAsync(conflict, cancellationToken);
            return;
        }

        // No Conflict: Accept change on server
        fileRecord.UpdateFile(sizeInBytes, newHash);
        await _fileRecordRepository.UpdateAsync(fileRecord, cancellationToken);

        // Broadcast Download jobs to other subscribed active devices
        await BroadcastDownloadJobsAsync(fileRecord.SyncFolderId, fileRecordId, clientDeviceId, cancellationToken);
    }

    public async Task ResolveConflictAsync(
        Guid conflictId,
        ConflictResolutionStrategy strategy,
        long clientFileSize,
        CancellationToken cancellationToken = default)
    {
        var conflict = await _conflictRepository.GetByIdAsync(conflictId, cancellationToken);
        if (conflict == null)
        {
            throw new KeyNotFoundException($"Conflict with ID '{conflictId}' was not found.");
        }

        var fileRecord = await _fileRecordRepository.GetByIdAsync(conflict.FileRecordId, cancellationToken);
        if (fileRecord == null)
        {
            throw new KeyNotFoundException($"FileRecord with ID '{conflict.FileRecordId}' was not found.");
        }

        // 1. Mark conflict resolved
        conflict.Resolve(strategy);
        await _conflictRepository.UpdateAsync(conflict, cancellationToken);

        // 2. Execute Strategy
        switch (strategy)
        {
            case ConflictResolutionStrategy.KeepClientVersion:
                // Accept client version as official server state
                fileRecord.UpdateFile(clientFileSize, conflict.ClientFileHash);
                await _fileRecordRepository.UpdateAsync(fileRecord, cancellationToken);

                // Broadcast download jobs to ALL other devices to pull this accepted version
                await BroadcastDownloadJobsAsync(fileRecord.SyncFolderId, fileRecord.Id, conflict.ClientDeviceId, cancellationToken);
                break;

            case ConflictResolutionStrategy.KeepServerVersion:
                // Overwrite client's local copy by telling client to download server's version
                var downloadJob = SyncJob.Create(conflict.ClientDeviceId, fileRecord.Id, "Download");
                await _syncJobRepository.AddAsync(downloadJob, cancellationToken);
                break;

            case ConflictResolutionStrategy.KeepBothAsCopies:
                // Construct a clean conflicted copy path (e.g., "docs/notes (Conflicted Copy).txt")
                var copyPath = BuildConflictedPath(fileRecord.RelativePath);

                var copyRecord = FileRecord.Create(
                    fileRecord.SyncFolderId,
                    copyPath,
                    clientFileSize,
                    conflict.ClientFileHash);

                await _fileRecordRepository.AddAsync(copyRecord, cancellationToken);

                // Ask the client device to upload the payload for this new conflicted copy record
                var uploadJob = SyncJob.Create(conflict.ClientDeviceId, copyRecord.Id, "Upload");
                await _syncJobRepository.AddAsync(uploadJob, cancellationToken);
                break;
        }
    }

    private async Task BroadcastDownloadJobsAsync(
        Guid syncFolderId,
        Guid fileRecordId,
        Guid sourceDeviceId,
        CancellationToken cancellationToken)
    {
        var subscriptions = await _subscriptionRepository.GetBySyncFolderIdAsync(syncFolderId, cancellationToken);

        foreach (var sub in subscriptions)
        {
            if (sub.DeviceId == sourceDeviceId || !sub.IsSyncEnabled)
                continue;

            var downloadJob = SyncJob.Create(sub.DeviceId, fileRecordId, "Download");
            await _syncJobRepository.AddAsync(downloadJob, cancellationToken);
        }
    }

    private static string BuildConflictedPath(string originalPath)
    {
        var directory = Path.GetDirectoryName(originalPath);
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalPath);
        var extension = Path.GetExtension(originalPath);

        var newFileName = $"{fileNameWithoutExt} (Conflicted Copy){extension}";

        return string.IsNullOrEmpty(directory)
            ? newFileName
            : Path.Combine(directory, newFileName);
    }
}
