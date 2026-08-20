namespace SyncVault.Domain.SyncFolder;

public class SyncFolder
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string RelativePath { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private SyncFolder() { }

    public static SyncFolder Create(Guid userId, string name, string relativePath)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Sync folder name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(relativePath))
            throw new ArgumentException("Relative path is required.", nameof(relativePath));

        // Clean up leading/trailing slashes for path consistency across OS platforms
        var normalizedPath = relativePath.Trim().Trim('/', '\\');

        return new SyncFolder
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            RelativePath = normalizedPath,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Sync folder name cannot be empty.", nameof(newName));

        Name = newName.Trim();
    }

    public void UpdatePath(string newRelativePath)
    {
        if (string.IsNullOrWhiteSpace(newRelativePath))
            throw new ArgumentException("Relative path cannot be empty.", nameof(newRelativePath));

        RelativePath = newRelativePath.Trim().Trim('/', '\\');
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
