using System.Net.Http.Json;
using SyncVault.Client.Core.FileWatching;

namespace SyncVault.Client.Core.Synchronization;

public class ApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(HttpClient httpClient)
    {
        // The BaseUrl (http://localhost:5147) and the AuthInterceptor
        // will be automatically attached to this HttpClient by Dependency Injection.
        _httpClient = httpClient;
    }

    public async Task RegisterFileChangeAsync(
        Guid userId,
        Guid syncFolderId,
        FileChangedEventArgs fileEvent,
        string fileHash,
        long sizeInBytes,
        CancellationToken cancellationToken)
    {
        var payload = new
        {
            UserId = userId,
            SyncFolderId = syncFolderId,
            RelativePath = fileEvent.RelativePath,
            FileHash = fileHash,
            SizeInBytes = sizeInBytes
        };

        var response = await _httpClient.PostAsJsonAsync("/api/files", payload, cancellationToken);

        // Throws an exception if the server returns a 400 or 500 level error
        response.EnsureSuccessStatusCode();
    }

    // You will need a small DTO to represent the incoming job data
    public class SyncJobDto
    {
        public Guid Id { get; set; }
        public Guid SyncFolderId { get; set; }
        public string RelativePath { get; set; } = string.Empty;
        public string FileHash { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
    }

    public async Task<List<SyncJobDto>> GetPendingJobsAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        // Call the server to get jobs specifically assigned to this device
        var response = await _httpClient.GetAsync($"/api/sync/pending?deviceId={deviceId}", cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<SyncJobDto>>(cancellationToken: cancellationToken)
               ?? new List<SyncJobDto>();
    }

    public async Task<Stream> DownloadFileStreamAsync(string downloadUrl, CancellationToken cancellationToken)
    {
        // HttpCompletionOption.ResponseHeadersRead ensures we don't load a 5GB file into RAM all at once.
        // It starts streaming the file to the hard drive immediately.
        var response = await _httpClient.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStreamAsync(cancellationToken);
    }

    public async Task AcknowledgeJobCompleteAsync(Guid jobId, CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsync($"/api/sync/jobs/{jobId}/complete", null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    // Add these small classes to map the JSON data
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Guid DeviceId { get; set; }
    }

    public class LoginResponse
    {
        public Guid UserId { get; set; }
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

    // Add this method inside the ApiClient class
    public async Task<LoginResponse?> LoginAsync(string email, string password, Guid deviceId, CancellationToken cancellationToken = default)
    {
        var request = new LoginRequest { Email = email, Password = password, DeviceId = deviceId };

        var response = await _httpClient.PostAsJsonAsync("/api/auth/login", request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null; // Login failed (wrong password, etc.)
        }

        return await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken: cancellationToken);
    }
}
