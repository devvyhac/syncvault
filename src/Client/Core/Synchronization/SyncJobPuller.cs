using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SyncVault.Client.Core.Storage;
using SyncVault.Client.Core.FileWatching;

namespace SyncVault.Client.Core.Synchronization;

public class SyncJobPuller : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ApiClient _apiClient;
    private readonly IFileWatcherService _fileWatcher;

    // Inject the FileWatcherService so we can use the Ignore List
    public SyncJobPuller(IServiceScopeFactory scopeFactory, ApiClient apiClient, IFileWatcherService fileWatcher)
    {
        _scopeFactory = scopeFactory;
        _apiClient = apiClient;
        _fileWatcher = fileWatcher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await PollServerForJobsAsync(stoppingToken);
        }
    }

    private async Task PollServerForJobsAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LocalDbContext>();

            var session = db.Sessions.FirstOrDefault();
            if (session == null || string.IsNullOrEmpty(session.AccessToken)) return;

            var jobs = await _apiClient.GetPendingJobsAsync(session.DeviceId, cancellationToken);

            foreach (var job in jobs)
            {
                // 1. Find where this folder lives on the user's hard drive
                var localFolder = db.SyncFolders.FirstOrDefault(f => f.ServerSyncFolderId == job.SyncFolderId);
                if (localFolder == null || !localFolder.IsSyncEnabled) continue;

                // 2. Construct the exact OS path (e.g., /home/user/SyncVault/documents/notes.txt)
                string fullPath = Path.Combine(localFolder.LocalPath, job.RelativePath);

                // 3. Ensure the sub-directories exist before we try to save a file inside them
                string? directoryPath = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                try
                {
                    // 4. ACTIVATE THE SHIELD: Tell the FileWatcher to ignore OS events for this file
                    _fileWatcher.IgnoreFile(fullPath);

                    // 5. Download the file stream and write it directly to the hard drive
                    using Stream networkStream = await _apiClient.DownloadFileStreamAsync(job.DownloadUrl, cancellationToken);

                    // FileMode.Create overwrites the file if it already exists
                    using FileStream fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);

                    await networkStream.CopyToAsync(fileStream, cancellationToken);

                    // 6. Tell the server we finished, so it clears the job from the queue
                    await _apiClient.AcknowledgeJobCompleteAsync(job.Id, cancellationToken);

                    Console.WriteLine($"Successfully downloaded and saved: {job.RelativePath}");
                }
                finally
                {
                    // 7. DEACTIVATE THE SHIELD: We use a 'finally' block so that even if the download crashes
                    // halfway through, the file is never permanently stuck in the ignore list.
                    _fileWatcher.UnignoreFile(fullPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to poll server: {ex.Message}");
        }
    }
}
