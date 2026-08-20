using Microsoft.EntityFrameworkCore;
using SyncVault.Domain.Device;
using SyncVault.Domain.FileRecord;
using SyncVault.Domain.FolderSubscription;
using SyncVault.Domain.SyncConflict;
using SyncVault.Domain.SyncFolder;
using SyncVault.Domain.SyncJob;
using SyncVault.Domain.User;

namespace SyncVault.Server.Persistence;

public class SyncVaultDbContext : DbContext
{
    public SyncVaultDbContext(DbContextOptions<SyncVaultDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<SyncFolder> SyncFolders => Set<SyncFolder>();
    public DbSet<FolderSubscription> FolderSubscriptions => Set<FolderSubscription>();
    public DbSet<FileRecord> FileRecords => Set<FileRecord>();
    public DbSet<SyncJob> SyncJobs => Set<SyncJob>();
    public DbSet<SyncConflict> SyncConflicts => Set<SyncConflict>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- User Configuration ---
        modelBuilder.Entity<User>(builder =>
        {
            builder.HasKey(u => u.Id);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
            builder.Property(u => u.Username).IsRequired().HasMaxLength(100);
            builder.Property(u => u.PasswordHash).IsRequired();
        });

        // --- Device Configuration ---
        modelBuilder.Entity<Device>(builder =>
        {
            builder.HasKey(d => d.Id);
            builder.HasIndex(d => new { d.UserId, d.DeviceIdentifier }).IsUnique();
            builder.Property(d => d.Name).IsRequired().HasMaxLength(100);
            builder.Property(d => d.DeviceIdentifier).IsRequired().HasMaxLength(256);
            builder.Property(d => d.OperatingSystem).IsRequired().HasMaxLength(50);
        });

        // --- SyncFolder Configuration ---
        modelBuilder.Entity<SyncFolder>(builder =>
        {
            builder.HasKey(sf => sf.Id);
            builder.HasIndex(sf => new { sf.UserId, sf.RelativePath }).IsUnique();
            builder.Property(sf => sf.Name).IsRequired().HasMaxLength(100);
            builder.Property(sf => sf.RelativePath).IsRequired().HasMaxLength(500);
        });

        // --- FolderSubscription Configuration ---
        modelBuilder.Entity<FolderSubscription>(builder =>
        {
            builder.HasKey(fs => fs.Id);
            builder.HasIndex(fs => new { fs.DeviceId, fs.SyncFolderId }).IsUnique();
            builder.Property(fs => fs.LocalPath).IsRequired().HasMaxLength(500);
        });

        // --- FileRecord Configuration ---
        modelBuilder.Entity<FileRecord>(builder =>
        {
            builder.HasKey(fr => fr.Id);
            builder.HasIndex(fr => new { fr.SyncFolderId, fr.RelativePath }).IsUnique();
            builder.Property(fr => fr.RelativePath).IsRequired().HasMaxLength(500);
            builder.Property(fr => fr.FileHash).IsRequired().HasMaxLength(128);
        });

        // --- SyncJob Configuration ---
        modelBuilder.Entity<SyncJob>(builder =>
        {
            builder.HasKey(sj => sj.Id);
            builder.Property(sj => sj.JobType).IsRequired().HasMaxLength(50);
            builder.Property(sj => sj.Status).HasConversion<string>();
        });

        // --- SyncConflict Configuration ---
        modelBuilder.Entity<SyncConflict>(builder =>
        {
            builder.HasKey(sc => sc.Id);
            builder.Property(sc => sc.ServerFileHash).IsRequired().HasMaxLength(128);
            builder.Property(sc => sc.ClientFileHash).IsRequired().HasMaxLength(128);
            builder.Property(sc => sc.Resolution).HasConversion<string>();
        });

        // --- RefreshToken Configuration ---
        modelBuilder.Entity<RefreshToken>(builder =>
        {
            builder.HasKey(rt => rt.Id);
            builder.HasIndex(rt => rt.Token).IsUnique();
            builder.Property(rt => rt.Token).IsRequired();
            builder.Property(rt => rt.UserId).IsRequired();
            builder.Property(rt => rt.DeviceId).IsRequired();
            builder.Property(rt => rt.CreatedAt).IsRequired();
            builder.Property(rt => rt.ExpiresAt).IsRequired();
        });
    }
}
