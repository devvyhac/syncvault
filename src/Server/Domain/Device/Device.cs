namespace SyncVault.Domain.Device;

public class Device
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string DeviceIdentifier { get; private set; } = string.Empty;
    public string OperatingSystem { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public DateTime LastSeenAt { get; private set; }

    private Device() { }

    public static Device Register(Guid userId, string name, string deviceIdentifier, string operatingSystem)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Device name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(deviceIdentifier))
            throw new ArgumentException("Device identifier is required.", nameof(deviceIdentifier));

        if (string.IsNullOrWhiteSpace(operatingSystem))
            throw new ArgumentException("Operating system is required.", nameof(operatingSystem));

        var now = DateTime.UtcNow;

        return new Device
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            DeviceIdentifier = deviceIdentifier.Trim(),
            OperatingSystem = operatingSystem.Trim(),
            IsActive = true,
            RegisteredAt = now,
            LastSeenAt = now
        };
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("New device name cannot be empty.", nameof(newName));

        Name = newName.Trim();
    }

    public void UpdateLastSeen()
    {
        LastSeenAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
