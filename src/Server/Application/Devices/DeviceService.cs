using SyncVault.Domain.Device;

namespace SyncVault.Application.Devices;

public class DeviceService
{
    private readonly IDeviceRepository _deviceRepository;

    public DeviceService(IDeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<Device> RegisterDeviceAsync(
        Guid userId,
        string name,
        string deviceIdentifier,
        string operatingSystem,
        CancellationToken cancellationToken = default)
    {
        // Check if this physical machine is already registered for this user
        var existingDevice = await _deviceRepository.GetByIdentifierAsync(userId, deviceIdentifier, cancellationToken);

        if (existingDevice != null)
        {
            // Device exists: update its last seen timestamp and active status
            existingDevice.UpdateLastSeen();
            if (!existingDevice.IsActive)
            {
                // Re-activate if it was previously deactivated
                existingDevice.Rename(name);
            }

            await _deviceRepository.UpdateAsync(existingDevice, cancellationToken);
            return existingDevice;
        }

        // New device: create and add to repository
        var newDevice = Device.Register(userId, name, deviceIdentifier, operatingSystem);

        await _deviceRepository.AddAsync(newDevice, cancellationToken);

        return newDevice;
    }

    public async Task<IReadOnlyList<Device>> GetUserDevicesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _deviceRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task RenameDeviceAsync(Guid userId, Guid deviceId, string newName, CancellationToken cancellationToken = default)
    {
        var device = await _deviceRepository.GetByIdAsync(deviceId, cancellationToken);

        if (device == null)
        {
            throw new KeyNotFoundException($"Device with ID '{deviceId}' was not found.");
        }

        // Security boundary check: Ensure the device actually belongs to the requesting user
        if (device.UserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this device.");
        }

        device.Rename(newName);

        await _deviceRepository.UpdateAsync(device, cancellationToken);
    }

    public async Task DeactivateDeviceAsync(Guid userId, Guid deviceId, CancellationToken cancellationToken = default)
    {
        var device = await _deviceRepository.GetByIdAsync(deviceId, cancellationToken);

        if (device == null)
        {
            throw new KeyNotFoundException($"Device with ID '{deviceId}' was not found.");
        }

        if (device.UserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have permission to modify this device.");
        }

        device.Deactivate();

        await _deviceRepository.UpdateAsync(device, cancellationToken);
    }
}
