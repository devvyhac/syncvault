using Microsoft.EntityFrameworkCore;
using SyncVault.Application.Authentication;
using SyncVault.Application.Devices;
using SyncVault.Application.Files;
using SyncVault.Application.SyncFolders;
using SyncVault.Application.Synchronization;
using SyncVault.Domain.Device;
using SyncVault.Domain.FileRecord;
using SyncVault.Domain.FolderSubscription;
using SyncVault.Domain.SyncConflict;
using SyncVault.Domain.SyncFolder;
using SyncVault.Domain.SyncJob;
using SyncVault.Domain.User;
using SyncVault.Server.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers & OpenAPI/Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 1. Register DbContext with SQLite Provider
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SyncVaultDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Register Repositories (Scoped Lifecycle)
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();
builder.Services.AddScoped<ISyncFolderRepository, SyncFolderRepository>();
builder.Services.AddScoped<IFolderSubscriptionRepository, FolderSubscriptionRepository>();
builder.Services.AddScoped<IFileRecordRepository, FileRecordRepository>();
builder.Services.AddScoped<ISyncJobRepository, SyncJobRepository>();
builder.Services.AddScoped<ISyncConflictRepository, SyncConflictRepository>();

// 3. Register Application Services (Scoped Lifecycle)
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<DeviceService>();
builder.Services.AddScoped<SyncFolderService>();
builder.Services.AddScoped<FileService>();
builder.Services.AddScoped<SyncEngine>();

// Password hashing implementation
builder.Services.AddSingleton<SyncVault.Application.Authentication.IPasswordHasher, SyncVault.Application.Authentication.PasswordHasher>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // Enable developer tooling if needed
}

app.UseRouting();
app.UseHttpsRedirection();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
