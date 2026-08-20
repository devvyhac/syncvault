namespace SyncVault.Client.Core.FileWatching;

public enum FileChangeType
{
    CreatedOrModified,
    Deleted
}

public class FileChangedEventArgs : EventArgs
{
    public string RelativePath { get; }
    public string FullPath { get; }
    public FileChangeType ChangeType { get; }

    public FileChangedEventArgs(string relativePath, string fullPath, FileChangeType changeType)
    {
        RelativePath = relativePath;
        FullPath = fullPath;
        ChangeType = changeType;
    }
}
