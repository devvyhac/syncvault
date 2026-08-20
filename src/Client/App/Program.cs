using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SyncVault.Client.Core.FileWatching;
using SyncVault.Client.Core.JobQueue;
using SyncVault.Client.Core.Storage;
using SyncVault.Client.Core.Synchronization;
using SyncVault.Client.Core.Setup;

// 1. Create the modern Host Builder for Console Apps (This exposes the .Services property)
var builder = Host.CreateApplicationBuilder(args);

// 2. Configure the Dependency Injection Container
// A. Register the Local SQLite Database
builder.Services.AddDbContext<LocalDbContext>(options =>
    options.UseSqlite("Data Source=local_syncvault.db"));

// B. Register the Core Services
builder.Services.AddSingleton<ISyncJobQueue, SyncJobQueue>();
builder.Services.AddSingleton<IFileWatcherService, FileWatcherService>();
builder.Services.AddTransient<FileHashService>();

// C. Register the HTTP Client and Interceptor
builder.Services.AddTransient<AuthInterceptor>();

builder.Services.AddHttpClient<ApiClient>(client =>
{
    // Read base URL from environment variable `API_BASE_URL`, or from appsettings BaseUrl.
    // Fallback to the backend server address used by this project.
    var baseUrl = builder.Configuration["API_BASE_URL"]
       ?? builder.Configuration["BaseUrl"]
       ?? "http://localhost:5186";
    client.BaseAddress = new Uri(baseUrl);
})
.AddHttpMessageHandler<AuthInterceptor>();

// D. Register the Continuous Background Services
builder.Services.AddHostedService<SyncWorker>();
builder.Services.AddHostedService<SyncCoordinator>();
builder.Services.AddHostedService<SyncJobPuller>();

// A. Register the Setup Manager
builder.Services.AddTransient<ClientSetupManager>();

// 3. Build the Application
var host = builder.Build();

// 4. Ensure the local database file is created automatically on first launch
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
    db.Database.EnsureCreated();
    // Ensure the expected local tables exist in case migrations/history metadata exists
    var createSessions = @"CREATE TABLE IF NOT EXISTS Sessions (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        UserId TEXT NOT NULL,
        Email TEXT NOT NULL,
        Username TEXT NOT NULL,
        DeviceId TEXT NOT NULL,
        AccessToken TEXT NOT NULL,
        RefreshToken TEXT NOT NULL,
        AccessTokenExpiresAt TEXT NOT NULL
    );";

    var createSyncFolders = @"CREATE TABLE IF NOT EXISTS SyncFolders (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        ServerSyncFolderId TEXT NOT NULL,
        LocalPath TEXT NOT NULL,
        IsSyncEnabled INTEGER NOT NULL
    );";

    db.Database.ExecuteSqlRaw(createSessions);
    db.Database.ExecuteSqlRaw(createSyncFolders);
}

// B. Run the First-Run Setup before starting the background services
using (var scope = host.Services.CreateScope())
{
    var setupManager = scope.ServiceProvider.GetRequiredService<ClientSetupManager>();
    await setupManager.EnsureSetupCompleteAsync();
}

// 5. Keep the app running forever
await host.RunAsync();
