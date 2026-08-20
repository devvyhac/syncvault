using Microsoft.EntityFrameworkCore;

namespace SyncVault.Client.Core.Storage;

public class LocalDbContext : DbContext
{
    public DbSet<LocalSession> Sessions => Set<LocalSession>();
    public DbSet<LocalSyncFolder> SyncFolders => Set<LocalSyncFolder>();

    public LocalDbContext(DbContextOptions<LocalDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Ensure there is only ever one active session in the local database
        modelBuilder.Entity<LocalSession>(builder =>
        {
            builder.HasKey(s => s.Id);
            builder.HasIndex(s => s.UserId).IsUnique();
        });

        // Ensure a server folder is only mapped once on this local machine
        modelBuilder.Entity<LocalSyncFolder>(builder =>
        {
            builder.HasKey(f => f.Id);
            builder.HasIndex(f => f.ServerSyncFolderId).IsUnique();
            builder.HasIndex(f => f.LocalPath).IsUnique(); // A local path can't map to two server folders
        });
    }
}
