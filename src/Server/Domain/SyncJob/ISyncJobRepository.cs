namespace SyncVault.Domain.SyncJob;

public interface ISyncJobRepository
{
    Task<SyncJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SyncJob>> GetPendingJobsByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken = default);
    Task AddAsync(SyncJob syncJob, CancellationToken cancellationToken = default);
    Task UpdateAsync(SyncJob syncJob, CancellationToken cancellationToken = default);
}
