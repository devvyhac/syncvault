using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SyncVault.Client.Core.Storage;
using SyncVault.Client.Core.Synchronization;

namespace SyncVault.Client.Core.Setup;

public class ClientSetupManager
{
    private readonly IServiceProvider _serviceProvider;

    public ClientSetupManager(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task EnsureSetupCompleteAsync()
    {
        // We use a scope because this runs before the background services start
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
        var apiClient = scope.ServiceProvider.GetRequiredService<ApiClient>();

        var currentSession = db.Sessions.FirstOrDefault();

        // If a session exists and has a token, the user is already logged in. Setup is complete.
        if (currentSession != null && !string.IsNullOrEmpty(currentSession.AccessToken))
        {
            Console.WriteLine($"Welcome back! Resuming SyncVault for {currentSession.Email}...");
            return;
        }

        // --- FIRST RUN SETUP FLOW ---
        Console.WriteLine("--- SyncVault First-Run Setup ---");

        Console.Write("Enter your email: ");
        string email = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter your password: ");
        string password = ReadPasswordFromConsole();

        // Generate a unique ID for this specific computer
        Guid deviceId = Guid.NewGuid();

        Console.WriteLine("Authenticating...");
        var loginResponse = await apiClient.LoginAsync(email, password, deviceId);

        if (loginResponse == null)
        {
            Console.WriteLine("Authentication failed. Please restart the application and try again.");
            Environment.Exit(1); // Kill the app if login fails
        }

        // Save the successful session to the local SQLite database
        var newSession = new LocalSession
        {
            UserId = loginResponse.UserId,
            Email = email,
            DeviceId = deviceId,
            AccessToken = loginResponse.AccessToken,
            RefreshToken = loginResponse.RefreshToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(30)
        };

        db.Sessions.Add(newSession);

        // For now, we will also initialize the default sync folder path
        var defaultFolder = new LocalSyncFolder
        {
            ServerSyncFolderId = Guid.NewGuid(), // Normally we would fetch this from the server
            LocalPath = "/home/user/SyncVault",
            IsSyncEnabled = true
        };

        db.SyncFolders.Add(defaultFolder);

        await db.SaveChangesAsync();

        Console.WriteLine("Setup complete! Starting background synchronization engine...\n");
    }

    private static string ReadPasswordFromConsole()
    {
        var pwd = string.Empty;
        ConsoleKeyInfo key;
        while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
        {
            if (key.Key == ConsoleKey.Backspace && pwd.Length > 0)
            {
                pwd = pwd[0..^1];
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                pwd += key.KeyChar;
                Console.Write('*');
            }
        }
        Console.WriteLine();
        return pwd;
    }
}
