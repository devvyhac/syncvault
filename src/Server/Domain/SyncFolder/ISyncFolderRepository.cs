namespace SyncVault.Domain.SyncFolder;

public interface ISyncFolderRepository
{
    Task<SyncFolder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SyncFolder>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByPathAsync(Guid userId, string relativePath, CancellationToken cancellationToken = default);
    Task AddAsync(SyncFolder syncFolder, CancellationToken cancellationToken = default);
    Task UpdateAsync(SyncFolder syncFolder, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
