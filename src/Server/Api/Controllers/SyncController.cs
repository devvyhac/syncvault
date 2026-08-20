using Microsoft.AspNetCore.Mvc;
using SyncVault.Application.Synchronization;
using SyncVault.Domain.FileRecord;
using SyncVault.Domain.SyncConflict;
using SyncVault.Domain.SyncJob;

namespace SyncVault.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncController : ControllerBase
{
    private readonly SyncEngine _syncEngine;
    private readonly ISyncJobRepository _syncJobRepository;
    private readonly IFileRecordRepository _fileRecordRepository;

    public SyncController(
        SyncEngine syncEngine,
        ISyncJobRepository syncJobRepository,
        IFileRecordRepository fileRecordRepository)
    {
        _syncEngine = syncEngine;
        _syncJobRepository = syncJobRepository;
        _fileRecordRepository = fileRecordRepository;
    }

    public record ProcessFileChangeRequest(
        Guid ClientDeviceId,
        Guid FileRecordId,
        string ParentHash,
        string NewHash,
        long SizeInBytes);

    public record ResolveConflictRequest(
        ConflictResolutionStrategy Strategy,
        long ClientFileSize);

    public record PendingSyncJobDto(
        Guid Id,
        Guid SyncFolderId,
        string RelativePath,
        string FileHash,
        long SizeInBytes,
        string DownloadUrl);

    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingJobs(
        [FromQuery] Guid deviceId,
        CancellationToken cancellationToken)
    {
        if (deviceId == Guid.Empty)
        {
            return BadRequest(new { message = "DeviceId is required." });
        }

        var pendingJobs = await _syncJobRepository.GetPendingJobsByDeviceIdAsync(deviceId, cancellationToken);
        var response = new List<PendingSyncJobDto>();

        foreach (var job in pendingJobs)
        {
            var fileRecord = await _fileRecordRepository.GetByIdAsync(job.FileRecordId, cancellationToken);
            if (fileRecord == null)
            {
                continue;
            }

            // TODO: Replace this placeholder route with a real file access endpoint.
            string downloadUrl = Url.Action(
                action: "DownloadFile",
                controller: "Files",
                values: new { fileRecordId = fileRecord.Id },
                protocol: Request.Scheme)
                ?? $"{Request.Scheme}://{Request.Host}/api/files/{fileRecord.Id}/download";

            response.Add(new PendingSyncJobDto(
                job.Id,
                fileRecord.SyncFolderId,
                fileRecord.RelativePath,
                fileRecord.FileHash,
                fileRecord.SizeInBytes,
                downloadUrl));
        }

        return Ok(response);
    }

    [HttpPost("process-change")]
    public async Task<IActionResult> ProcessFileChange(
        [FromBody] ProcessFileChangeRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _syncEngine.ProcessIncomingFileChangeAsync(
                request.ClientDeviceId,
                request.FileRecordId,
                request.ParentHash,
                request.NewHash,
                request.SizeInBytes,
                cancellationToken);

            return Ok(new { message = "File change processed successfully." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("conflicts/{conflictId:guid}/resolve")]
    public async Task<IActionResult> ResolveConflict(
        Guid conflictId,
        [FromBody] ResolveConflictRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _syncEngine.ResolveConflictAsync(
                conflictId,
                request.Strategy,
                request.ClientFileSize,
                cancellationToken);

            return Ok(new { message = "Conflict resolved successfully." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
