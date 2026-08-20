using Microsoft.EntityFrameworkCore;
using SyncVault.Domain.FileRecord;

namespace SyncVault.Server.Persistence;

public class FileRecordRepository : IFileRecordRepository
{
    private readonly SyncVaultDbContext _context;

    public FileRecordRepository(SyncVaultDbContext context)
    {
        _context = context;
    }

    public async Task<FileRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.FileRecords
            .FirstOrDefaultAsync(fr => fr.Id == id, cancellationToken);
    }

    public async Task<FileRecord?> GetByPathAsync(Guid syncFolderId, string relativePath, CancellationToken cancellationToken = default)
    {
        return await _context.FileRecords
            .FirstOrDefaultAsync(fr => fr.SyncFolderId == syncFolderId && fr.RelativePath == relativePath, cancellationToken);
    }

    public async Task<IReadOnlyList<FileRecord>> GetByFolderIdAsync(Guid syncFolderId, CancellationToken cancellationToken = default)
    {
        return await _context.FileRecords
            .Where(fr => fr.SyncFolderId == syncFolderId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(FileRecord fileRecord, CancellationToken cancellationToken = default)
    {
        await _context.FileRecords.AddAsync(fileRecord, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(FileRecord fileRecord, CancellationToken cancellationToken = default)
    {
        _context.FileRecords.Update(fileRecord);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
