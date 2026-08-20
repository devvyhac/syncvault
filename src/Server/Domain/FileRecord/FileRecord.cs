namespace SyncVault.Domain.FileRecord;

public class FileRecord
{
    public Guid Id { get; private set; }
    public Guid SyncFolderId { get; private set; }
    public string RelativePath { get; private set; } = string.Empty;
    public long SizeInBytes { get; private set; }
    public string FileHash { get; private set; } = string.Empty;
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime LastModifiedAt { get; private set; }

    private FileRecord() { }

    public static FileRecord Create(Guid syncFolderId, string relativePath, long sizeInBytes, string fileHash)
    {
        if (syncFolderId == Guid.Empty)
            throw new ArgumentException("Sync folder ID cannot be empty.", nameof(syncFolderId));

        if (string.IsNullOrWhiteSpace(relativePath))
            throw new ArgumentException("Relative path is required.", nameof(relativePath));

        if (sizeInBytes < 0)
            throw new ArgumentOutOfRangeException(nameof(sizeInBytes), "File size cannot be negative.");

        if (string.IsNullOrWhiteSpace(fileHash))
            throw new ArgumentException("File hash is required.", nameof(fileHash));

        var now = DateTime.UtcNow;

        return new FileRecord
        {
            Id = Guid.NewGuid(),
            SyncFolderId = syncFolderId,
            RelativePath = relativePath.Trim().Trim('/', '\\'),
            SizeInBytes = sizeInBytes,
            FileHash = fileHash.Trim(),
            IsDeleted = false,
            CreatedAt = now,
            LastModifiedAt = now
        };
    }

    public void UpdateFile(long newSizeInBytes, string newFileHash)
    {
        if (newSizeInBytes < 0)
            throw new ArgumentOutOfRangeException(nameof(newSizeInBytes), "File size cannot be negative.");

        if (string.IsNullOrWhiteSpace(newFileHash))
            throw new ArgumentException("File hash cannot be empty.", nameof(newFileHash));

        SizeInBytes = newSizeInBytes;
        FileHash = newFileHash.Trim();
        IsDeleted = false;
        LastModifiedAt = DateTime.UtcNow;
    }

    public void MarkAsDeleted()
    {
        IsDeleted = true;
        LastModifiedAt = DateTime.UtcNow;
    }
}
