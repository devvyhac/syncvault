using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SyncVault.Client.Core.Storage;

namespace SyncVault.Client.Core.Synchronization;

public class AuthInterceptor : DelegatingHandler
{
    private readonly LocalDbContext _dbContext;

    public AuthInterceptor(LocalDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // 1. Grab the current active session from our local SQLite database
        var session = _dbContext.Sessions.FirstOrDefault();

        if (session != null && !string.IsNullOrEmpty(session.AccessToken))
        {
            // Attach the token to the outgoing request
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        }

        // 2. Let the HTTP request continue to the server
        var response = await base.SendAsync(request, cancellationToken);

        // 3. Catch a 401 Unauthorized error quietly
        if (response.StatusCode == HttpStatusCode.Unauthorized && session != null)
        {
            // Attempt to refresh the token
            bool refreshed = await TryRefreshTokenAsync(session, cancellationToken);

            if (refreshed)
            {
                // Update the header with the brand new token
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);

                // Retry the exact same request silently
                response = await base.SendAsync(request, cancellationToken);
            }
        }

        return response;
    }

    private async Task<bool> TryRefreshTokenAsync(LocalSession session, CancellationToken cancellationToken)
    {
        if (session == null || string.IsNullOrEmpty(session.RefreshToken)) return false;

        try
        {
            using var client = new HttpClient();
            // Use the same base URL as configured by the ApiClient.
            var baseUrl = Environment.GetEnvironmentVariable("API_BASE_URL")
               ?? Environment.GetEnvironmentVariable("BaseUrl")
               ?? "http://localhost:5186";
            client.BaseAddress = new Uri(baseUrl);

            var payload = new { RefreshToken = session.RefreshToken };
            var resp = await client.PostAsJsonAsync("/api/auth/refresh", payload, cancellationToken);
            if (!resp.IsSuccessStatusCode) return false;

            var json = await resp.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
            if (json == null) return false;

            if (json.RootElement.TryGetProperty("AccessToken", out var accessTokenEl))
            {
                session.AccessToken = accessTokenEl.GetString() ?? session.AccessToken;
            }
            if (json.RootElement.TryGetProperty("RefreshToken", out var refreshTokenEl))
            {
                session.RefreshToken = refreshTokenEl.GetString() ?? session.RefreshToken;
            }

            // Update expiry conservatively (30 minutes)
            session.AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(30);
            _dbContext.Sessions.Update(session);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
