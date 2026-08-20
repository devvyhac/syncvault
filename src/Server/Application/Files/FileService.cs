using SyncVault.Domain.FileRecord;
using SyncVault.Domain.SyncFolder;

namespace SyncVault.Application.Files;

public class FileService
{
    private readonly IFileRecordRepository _fileRecordRepository;
    private readonly ISyncFolderRepository _syncFolderRepository;

    public FileService(
        IFileRecordRepository fileRecordRepository,
        ISyncFolderRepository syncFolderRepository)
    {
        _fileRecordRepository = fileRecordRepository;
        _syncFolderRepository = syncFolderRepository;
    }

    public async Task<FileRecord> RegisterOrUpdateFileAsync(
        Guid userId,
        Guid syncFolderId,
        string relativePath,
        long sizeInBytes,
        string fileHash,
        CancellationToken cancellationToken = default)
    {
        // 1. Verify ownership of the SyncFolder
        var folder = await _syncFolderRepository.GetByIdAsync(syncFolderId, cancellationToken);
        if (folder == null || folder.UserId != userId)
        {
            throw new KeyNotFoundException("Sync folder not found or access denied.");
        }

        // 2. Check if a FileRecord already exists for this path inside this folder
        var existingFile = await _fileRecordRepository.GetByPathAsync(syncFolderId, relativePath, cancellationToken);

        if (existingFile != null)
        {
            // If the hash hasn't changed, the file content is identical (no work needed)
            if (existingFile.FileHash == fileHash && !existingFile.IsDeleted)
            {
                return existingFile;
            }

            // Update existing record with new metadata (also un-deletes if it was previously soft-deleted)
            existingFile.UpdateFile(sizeInBytes, fileHash);
            await _fileRecordRepository.UpdateAsync(existingFile, cancellationToken);
            return existingFile;
        }

        // 3. Brand new file: create and persist
        var newFile = FileRecord.Create(syncFolderId, relativePath, sizeInBytes, fileHash);
        await _fileRecordRepository.AddAsync(newFile, cancellationToken);
        return newFile;
    }

    public async Task DeleteFileAsync(
        Guid userId,
        Guid fileRecordId,
        CancellationToken cancellationToken = default)
    {
        var fileRecord = await _fileRecordRepository.GetByIdAsync(fileRecordId, cancellationToken);
        if (fileRecord == null)
        {
            throw new KeyNotFoundException("File record not found.");
        }

        // Verify folder ownership
        var folder = await _syncFolderRepository.GetByIdAsync(fileRecord.SyncFolderId, cancellationToken);
        if (folder == null || folder.UserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have permission to delete this file.");
        }

        fileRecord.MarkAsDeleted();
        await _fileRecordRepository.UpdateAsync(fileRecord, cancellationToken);
    }

    public async Task<IReadOnlyList<FileRecord>> GetFolderFilesAsync(
        Guid userId,
        Guid syncFolderId,
        CancellationToken cancellationToken = default)
    {
        var folder = await _syncFolderRepository.GetByIdAsync(syncFolderId, cancellationToken);
        if (folder == null || folder.UserId != userId)
        {
            throw new KeyNotFoundException("Sync folder not found or access denied.");
        }

        var allFiles = await _fileRecordRepository.GetByFolderIdAsync(syncFolderId, cancellationToken);

        // Filter out soft-deleted files for standard listings
        return allFiles.Where(f => !f.IsDeleted).ToList();
    }
}
