using Microsoft.EntityFrameworkCore;
using SyncVault.Domain.SyncJob;

namespace SyncVault.Server.Persistence;

public class SyncJobRepository : ISyncJobRepository
{
    private readonly SyncVaultDbContext _context;

    public SyncJobRepository(SyncVaultDbContext context)
    {
        _context = context;
    }

    public async Task<SyncJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.SyncJobs
            .FirstOrDefaultAsync(sj => sj.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<SyncJob>> GetPendingJobsByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        return await _context.SyncJobs
            .Where(sj => sj.DeviceId == deviceId && sj.Status == SyncJobStatus.Pending)
            .OrderBy(sj => sj.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(SyncJob syncJob, CancellationToken cancellationToken = default)
    {
        await _context.SyncJobs.AddAsync(syncJob, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(SyncJob syncJob, CancellationToken cancellationToken = default)
    {
        _context.SyncJobs.Update(syncJob);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
