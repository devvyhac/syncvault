using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using SyncVault.Client.Core.JobQueue;
using SyncVault.Client.Core.FileWatching;

namespace SyncVault.Client.Core.Synchronization;

// The inheritance here (: BackgroundService) is what fixes your exact error
public class SyncWorker : BackgroundService
{
    private readonly ISyncJobQueue _jobQueue;
    private readonly FileHashService _hashService;
    private readonly ApiClient _apiClient;

    public SyncWorker(ISyncJobQueue jobQueue, FileHashService hashService, ApiClient apiClient)
    {
        _jobQueue = jobQueue;
        _hashService = hashService;
        _apiClient = apiClient;
    }

    // This overrides the abstract method required by BackgroundService
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (FileChangedEventArgs fileEvent in _jobQueue.DequeueJobsAsync(stoppingToken))
        {
            await ProcessSingleFileAsync(fileEvent, stoppingToken);
        }
    }

    private async Task ProcessSingleFileAsync(FileChangedEventArgs fileEvent, CancellationToken cancellationToken)
    {
        try
        {
            // 1. Calculate the file's hash (safely handling file locks)
            string? fileHash = await _hashService.CalculateHashAsync(fileEvent.FullPath, cancellationToken);

            if (fileHash == null)
            {
                return; // File is locked, ignore for now
            }

            // Get file size
            long sizeInBytes = new FileInfo(fileEvent.FullPath).Length;

            // TODO: Fetch from LocalDbContext later
            Guid userId = Guid.Empty;
            Guid syncFolderId = Guid.Empty;

            // 2. Send to API
            await _apiClient.RegisterFileChangeAsync(
                userId,
                syncFolderId,
                fileEvent,
                fileHash,
                sizeInBytes,
                cancellationToken);

            Console.WriteLine($"Successfully synced file: {fileEvent.RelativePath}");
        }
        catch (HttpRequestException)
        {
            Console.WriteLine($"Network error while syncing {fileEvent.RelativePath}. Retrying later...");

            // Wait 5 seconds before blindly trying again
            await Task.Delay(5000, cancellationToken);

            // Re-Queue
            await _jobQueue.EnqueueJobAsync(fileEvent, cancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error syncing {fileEvent.RelativePath}: {ex.Message}");
        }
    }
}
