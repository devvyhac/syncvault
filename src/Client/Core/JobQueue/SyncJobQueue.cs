using System.Threading.Channels;
using SyncVault.Client.Core.FileWatching;

namespace SyncVault.Client.Core.JobQueue;

public class SyncJobQueue : ISyncJobQueue
{
    // This is the "pipe" that safely passes data between threads
    private readonly Channel<FileChangedEventArgs> _queue;

    public SyncJobQueue()
    {
        // Unbounded means the queue can grow as large as it needs to
        // if a user drops 10,000 files at once.
        var options = new UnboundedChannelOptions
        {
            SingleWriter = false, // We might have multiple things adding jobs later
            SingleReader = false  // We will definitely have multiple concurrent workers reading
        };

        _queue = Channel.CreateUnbounded<FileChangedEventArgs>(options);
    }

    public async ValueTask EnqueueJobAsync(FileChangedEventArgs job, CancellationToken cancellationToken = default)
    {
        // Push the job into the back of the queue
        await _queue.Writer.WriteAsync(job, cancellationToken);
    }

    public IAsyncEnumerable<FileChangedEventArgs> DequeueJobsAsync(CancellationToken cancellationToken = default)
    {
        // Workers will sit here and wait. As soon as a job enters the queue,
        // it slides out to the next available worker automatically.
        return _queue.Reader.ReadAllAsync(cancellationToken);
    }
}
