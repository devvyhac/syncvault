using Microsoft.AspNetCore.Mvc;
using SyncVault.Application.Files;

namespace SyncVault.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly FileService _fileService;

    public FilesController(FileService fileService)
    {
        _fileService = fileService;
    }

    public record RegisterOrUpdateFileRequest(
        Guid UserId,
        Guid SyncFolderId,
        string RelativePath,
        long SizeInBytes,
        string FileHash);

    [HttpPost]
    public async Task<IActionResult> RegisterOrUpdateFile(
        [FromBody] RegisterOrUpdateFileRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var fileRecord = await _fileService.RegisterOrUpdateFileAsync(
                request.UserId,
                request.SyncFolderId,
                request.RelativePath,
                request.SizeInBytes,
                request.FileHash,
                cancellationToken);

            return Ok(fileRecord);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("folder/{syncFolderId:guid}")]
    public async Task<IActionResult> GetFolderFiles(
        Guid syncFolderId,
        [FromQuery] Guid userId,
        CancellationToken cancellationToken)
    {
        try
        {
            var files = await _fileService.GetFolderFilesAsync(userId, syncFolderId, cancellationToken);
            return Ok(files);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{fileRecordId:guid}")]
    public async Task<IActionResult> DeleteFile(
        Guid fileRecordId,
        [FromQuery] Guid userId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _fileService.DeleteFileAsync(userId, fileRecordId, cancellationToken);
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
