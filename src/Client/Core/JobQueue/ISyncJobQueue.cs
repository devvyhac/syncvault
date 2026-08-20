using SyncVault.Client.Core.FileWatching;

namespace SyncVault.Client.Core.JobQueue;

public interface ISyncJobQueue
{
    // The File Watcher will call this to drop a file into the queue
    ValueTask EnqueueJobAsync(FileChangedEventArgs job, CancellationToken cancellationToken = default);

    // The concurrent workers will call this to pull files out of the queue
    IAsyncEnumerable<FileChangedEventArgs> DequeueJobsAsync(CancellationToken cancellationToken = default);
}
