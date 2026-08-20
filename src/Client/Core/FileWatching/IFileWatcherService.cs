namespace SyncVault.Client.Core.FileWatching;

public interface IFileWatcherService
{
    string? WatchedDirectory { get; }
    event EventHandler<FileChangedEventArgs>? FileChanged;
    void StartWatching(string directoryPath);
    void StopWatching();

    // Add these two lines
    void IgnoreFile(string fullPath);
    void UnignoreFile(string fullPath);
}
