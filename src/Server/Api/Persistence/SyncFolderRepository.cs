using Microsoft.EntityFrameworkCore;
using SyncVault.Domain.SyncFolder;

namespace SyncVault.Server.Persistence;

public class SyncFolderRepository : ISyncFolderRepository
{
    private readonly SyncVaultDbContext _context;

    public SyncFolderRepository(SyncVaultDbContext context)
    {
        _context = context;
    }

    public async Task<SyncFolder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.SyncFolders.FirstOrDefaultAsync(sf => sf.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<SyncFolder>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.SyncFolders
            .Where(sf => sf.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByPathAsync(Guid userId, string relativePath, CancellationToken cancellationToken = default)
    {
        return await _context.SyncFolders
            .AnyAsync(sf => sf.UserId == userId && sf.RelativePath == relativePath, cancellationToken);
    }

    public async Task AddAsync(SyncFolder syncFolder, CancellationToken cancellationToken = default)
    {
        await _context.SyncFolders.AddAsync(syncFolder, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(SyncFolder syncFolder, CancellationToken cancellationToken = default)
    {
        _context.SyncFolders.Update(syncFolder);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var syncFolder = await GetByIdAsync(id, cancellationToken);
        if (syncFolder != null)
        {
            _context.SyncFolders.Remove(syncFolder);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
