namespace SyncVault.Domain.FileRecord;

public interface IFileRecordRepository
{
    Task<FileRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FileRecord?> GetByPathAsync(Guid syncFolderId, string relativePath, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FileRecord>> GetByFolderIdAsync(Guid syncFolderId, CancellationToken cancellationToken = default);
    Task AddAsync(FileRecord fileRecord, CancellationToken cancellationToken = default);
    Task UpdateAsync(FileRecord fileRecord, CancellationToken cancellationToken = default);
}
