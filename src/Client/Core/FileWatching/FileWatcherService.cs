using System.Collections.Concurrent;

namespace SyncVault.Client.Core.FileWatching;

public class FileWatcherService : IFileWatcherService, IDisposable
{
    private FileSystemWatcher? _watcher;

    // Existing: Holds our debounce timers
    private readonly ConcurrentDictionary<string, Timer> _debounceTimers = new();
    private readonly int _debounceWaitTimeMs = 200;

    // NEW: The Ignore List. Holds files we are currently downloading.
    private readonly ConcurrentDictionary<string, byte> _ignoredFiles = new(StringComparer.OrdinalIgnoreCase);

    public string? WatchedDirectory { get; private set; }
    public event EventHandler<FileChangedEventArgs>? FileChanged;

    public void StartWatching(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            try
            {
                Directory.CreateDirectory(directoryPath);
            }
            catch (Exception ex)
            {
                throw new DirectoryNotFoundException($"Cannot watch directory. Path does not exist and could not be created: {directoryPath}. {ex.Message}", ex);
            }
        }

        WatchedDirectory = directoryPath;

        _watcher = new FileSystemWatcher(directoryPath)
        {
            IncludeSubdirectories = true,
            EnableRaisingEvents = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size
        };

        _watcher.Created += (sender, e) => DebounceEvent(e.FullPath, e.Name, FileChangeType.CreatedOrModified);
        _watcher.Changed += (sender, e) => DebounceEvent(e.FullPath, e.Name, FileChangeType.CreatedOrModified);
        _watcher.Deleted += (sender, e) => DebounceEvent(e.FullPath, e.Name, FileChangeType.Deleted);
    }

    public void StopWatching()
    {
        if (_watcher != null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Dispose();
            _watcher = null;
        }
        WatchedDirectory = null;
    }

    // NEW: Method to add a file to the ignore list before downloading
    public void IgnoreFile(string fullPath)
    {
        _ignoredFiles.TryAdd(fullPath, 0); // 0 is just a dummy value, we only care about the path (the key)
    }

    // NEW: Method to remove a file from the ignore list after downloading is done
    public void UnignoreFile(string fullPath)
    {
        _ignoredFiles.TryRemove(fullPath, out _);
    }

    private void DebounceEvent(string fullPath, string? relativePath, FileChangeType changeType)
    {
        if (string.IsNullOrEmpty(relativePath)) return;

        // NEW: The Shield! If we are downloading this file, ignore the OS completely.
        if (_ignoredFiles.ContainsKey(fullPath))
        {
            return;
        }

        _debounceTimers.AddOrUpdate(
            fullPath,
            key => new Timer(OnTimerFired, new FileChangedEventArgs(relativePath, fullPath, changeType), _debounceWaitTimeMs, Timeout.Infinite),
            (key, existingTimer) =>
            {
                existingTimer.Change(_debounceWaitTimeMs, Timeout.Infinite);
                return existingTimer;
            });
    }

    private void OnTimerFired(object? state)
    {
        if (state is FileChangedEventArgs args)
        {
            _debounceTimers.TryRemove(args.FullPath, out var timer);
            timer?.Dispose();
            FileChanged?.Invoke(this, args);
        }
    }

    public void Dispose()
    {
        StopWatching();
    }
}
