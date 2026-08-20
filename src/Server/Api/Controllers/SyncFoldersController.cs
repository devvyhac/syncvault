using Microsoft.AspNetCore.Mvc;
using SyncVault.Application.SyncFolders;

namespace SyncVault.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncFoldersController : ControllerBase
{
    private readonly SyncFolderService _syncFolderService;

    public SyncFoldersController(SyncFolderService syncFolderService)
    {
        _syncFolderService = syncFolderService;
    }

    public record CreateFolderRequest(Guid UserId, string Name, string RelativePath);
    public record SubscribeDeviceRequest(Guid UserId, Guid DeviceId, string LocalPath);

    [HttpPost]
    public async Task<IActionResult> CreateFolder([FromBody] CreateFolderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var folder = await _syncFolderService.CreateFolderAsync(
                request.UserId,
                request.Name,
                request.RelativePath,
                cancellationToken);

            return CreatedAtAction(nameof(GetUserFolders), new { userId = request.UserId }, folder);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetUserFolders(Guid userId, CancellationToken cancellationToken)
    {
        var folders = await _syncFolderService.GetUserFoldersAsync(userId, cancellationToken);
        return Ok(folders);
    }

    [HttpGet("device/{deviceId:guid}/subscriptions")]
    public async Task<IActionResult> GetDeviceSubscriptions(Guid deviceId, CancellationToken cancellationToken)
    {
        var subscriptions = await _syncFolderService.GetDeviceSubscriptionsAsync(deviceId, cancellationToken);
        return Ok(subscriptions);
    }

    [HttpPost("{syncFolderId:guid}/subscribe")]
    public async Task<IActionResult> SubscribeDevice(
        Guid syncFolderId,
        [FromBody] SubscribeDeviceRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var subscription = await _syncFolderService.SubscribeDeviceAsync(
                request.UserId,
                request.DeviceId,
                syncFolderId,
                request.LocalPath,
                cancellationToken);

            return Ok(subscription);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("subscriptions/{subscriptionId:guid}")]
    public async Task<IActionResult> UnsubscribeDevice(
        Guid subscriptionId,
        [FromQuery] Guid userId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _syncFolderService.UnsubscribeDeviceAsync(userId, subscriptionId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
