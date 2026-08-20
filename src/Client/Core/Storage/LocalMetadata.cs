namespace SyncVault.Client.Core.Storage;

// Tracks who is currently logged into the desktop client
public class LocalSession
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public Guid DeviceId { get; set; }

    // The Two-Token System
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;

    // So the client knows when to ask for a new token BEFORE it makes a failed request
    public DateTime AccessTokenExpiresAt { get; set; }
}

// Tracks which folders on this computer are actively syncing
public class LocalSyncFolder
{
    public int Id { get; set; } // Local primary key
    public Guid ServerSyncFolderId { get; set; } // The ID the server knows this folder by
    public string LocalPath { get; set; } = string.Empty; // e.g., /home/user/SyncVault
    public bool IsSyncEnabled { get; set; } = true;
}
