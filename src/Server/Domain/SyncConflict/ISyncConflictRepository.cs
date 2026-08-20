namespace SyncVault.Domain.SyncConflict;

public interface ISyncConflictRepository
{
    Task<SyncConflict?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SyncConflict>> GetUnresolvedByFileRecordIdAsync(Guid fileRecordId, CancellationToken cancellationToken = default);
    Task AddAsync(SyncConflict conflict, CancellationToken cancellationToken = default);
    Task UpdateAsync(SyncConflict conflict, CancellationToken cancellationToken = default);
}
