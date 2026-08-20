using Microsoft.AspNetCore.Mvc;
using SyncVault.Application.Devices;

namespace SyncVault.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly DeviceService _deviceService;

    public DevicesController(DeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    public record RegisterDeviceRequest(Guid UserId, string Name, string DeviceIdentifier, string OperatingSystem);
    public record RenameDeviceRequest(Guid UserId, string NewName);

    [HttpPost]
    public async Task<IActionResult> RegisterDevice([FromBody] RegisterDeviceRequest request, CancellationToken cancellationToken)
    {
        var device = await _deviceService.RegisterDeviceAsync(
            request.UserId,
            request.Name,
            request.DeviceIdentifier,
            request.OperatingSystem,
            cancellationToken);

        return Ok(device);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetUserDevices(Guid userId, CancellationToken cancellationToken)
    {
        var devices = await _deviceService.GetUserDevicesAsync(userId, cancellationToken);
        return Ok(devices);
    }

    [HttpPut("{deviceId:guid}/rename")]
    public async Task<IActionResult> RenameDevice(Guid deviceId, [FromBody] RenameDeviceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _deviceService.RenameDeviceAsync(request.UserId, deviceId, request.NewName, cancellationToken);
            return NoContent(); // 204 No Content is standard for successful updates with no return payload
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    [HttpDelete("{deviceId:guid}")]
    public async Task<IActionResult> DeactivateDevice(Guid deviceId, [FromQuery] Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            await _deviceService.DeactivateDeviceAsync(userId, deviceId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }
}
