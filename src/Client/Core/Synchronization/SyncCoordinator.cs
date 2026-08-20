using Microsoft.Extensions.Hosting;
using SyncVault.Client.Core.FileWatching;
using SyncVault.Client.Core.JobQueue;
using SyncVault.Client.Core.Storage;
using System.IO;

namespace SyncVault.Client.Core.Synchronization;

public class SyncCoordinator : BackgroundService
{
    private readonly IFileWatcherService _fileWatcher;
    private readonly ISyncJobQueue _jobQueue;
    private readonly LocalDbContext _db;

    public SyncCoordinator(IFileWatcherService fileWatcher, ISyncJobQueue jobQueue, LocalDbContext db)
    {
        _fileWatcher = fileWatcher;
        _jobQueue = jobQueue;
        _db = db;

        // Subscribe to the watcher's event
        _fileWatcher.FileChanged += OnFileChanged;
    }

    // This REPLACES your public void Start() method.
    // .NET will automatically call this method when the application starts.
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Fetch the first local sync folder from the DB, or fallback to a sensible default
        var localFolder = _db.SyncFolders.FirstOrDefault()?.LocalPath;
        if (string.IsNullOrWhiteSpace(localFolder))
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            localFolder = Path.Combine(home, "SyncVault");
        }

        // If path uses the placeholder /home/user, map it to the current user's home
        if (localFolder.StartsWith("/home/user"))
        {
            var remainder = localFolder["/home/user".Length..].TrimStart(Path.DirectorySeparatorChar);
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            localFolder = Path.Combine(home, remainder);
        }

        // Ensure the directory exists so the FileWatcher can start
        try
        {
            if (!Directory.Exists(localFolder))
            {
                Directory.CreateDirectory(localFolder);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: failed to create local sync folder '{localFolder}': {ex.Message}");
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            localFolder = Path.Combine(home, "SyncVault");
            Directory.CreateDirectory(localFolder);
        }

        _fileWatcher.StartWatching(localFolder);

        return Task.CompletedTask;
    }

    private async void OnFileChanged(object? sender, FileChangedEventArgs e)
    {
        try
        {
            // Safely attempt to drop the file into the queue
            await _jobQueue.EnqueueJobAsync(e);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to queue file {e.RelativePath}. Error: {ex.Message}");
        }
    }

    // This guarantees we clean up the event subscription when the app closes
    public override void Dispose()
    {
        _fileWatcher.FileChanged -= OnFileChanged;
        base.Dispose();
    }
}
