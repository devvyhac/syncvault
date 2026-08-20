using Microsoft.EntityFrameworkCore;
using SyncVault.Domain.FolderSubscription;

namespace SyncVault.Server.Persistence;

public class FolderSubscriptionRepository : IFolderSubscriptionRepository
{
    private readonly SyncVaultDbContext _context;

    public FolderSubscriptionRepository(SyncVaultDbContext context)
    {
        _context = context;
    }

    public async Task<FolderSubscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.FolderSubscriptions
            .FirstOrDefaultAsync(fs => fs.Id == id, cancellationToken);
    }

    public async Task<FolderSubscription?> GetByDeviceAndFolderAsync(Guid deviceId, Guid syncFolderId, CancellationToken cancellationToken = default)
    {
        return await _context.FolderSubscriptions
            .FirstOrDefaultAsync(fs => fs.DeviceId == deviceId && fs.SyncFolderId == syncFolderId, cancellationToken);
    }

    public async Task<IReadOnlyList<FolderSubscription>> GetByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        return await _context.FolderSubscriptions
            .Where(fs => fs.DeviceId == deviceId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FolderSubscription>> GetBySyncFolderIdAsync(Guid syncFolderId, CancellationToken cancellationToken = default)
    {
        return await _context.FolderSubscriptions
            .Where(fs => fs.SyncFolderId == syncFolderId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(FolderSubscription subscription, CancellationToken cancellationToken = default)
    {
        await _context.FolderSubscriptions.AddAsync(subscription, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(FolderSubscription subscription, CancellationToken cancellationToken = default)
    {
        _context.FolderSubscriptions.Update(subscription);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var subscription = await GetByIdAsync(id, cancellationToken);
        if (subscription != null)
        {
            _context.FolderSubscriptions.Remove(subscription);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
