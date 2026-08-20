using Microsoft.EntityFrameworkCore;
using SyncVault.Domain.SyncConflict;

namespace SyncVault.Server.Persistence;

public class SyncConflictRepository : ISyncConflictRepository
{
    private readonly SyncVaultDbContext _context;

    public SyncConflictRepository(SyncVaultDbContext context)
    {
        _context = context;
    }

    public async Task<SyncConflict?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.SyncConflicts
            .FirstOrDefaultAsync(sc => sc.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<SyncConflict>> GetUnresolvedByFileRecordIdAsync(Guid fileRecordId, CancellationToken cancellationToken = default)
    {
        return await _context.SyncConflicts
            .Where(sc => sc.FileRecordId == fileRecordId && sc.Resolution == ConflictResolutionStrategy.Unresolved)
            .OrderBy(sc => sc.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(SyncConflict conflict, CancellationToken cancellationToken = default)
    {
        await _context.SyncConflicts.AddAsync(conflict, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(SyncConflict conflict, CancellationToken cancellationToken = default)
    {
        _context.SyncConflicts.Update(conflict);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
