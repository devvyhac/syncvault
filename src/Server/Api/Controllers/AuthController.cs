using Microsoft.AspNetCore.Mvc;
using SyncVault.Application.Authentication;

namespace SyncVault.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly TokenService _tokenService;
    private readonly SyncVault.Domain.User.IUserRepository _userRepository;

    // Inject the TokenService and repository alongside your existing AuthService
    public AuthController(AuthService authService, TokenService tokenService, SyncVault.Domain.User.IUserRepository userRepository)
    {
        _authService = authService;
        _tokenService = tokenService;
        _userRepository = userRepository;
    }

    public record RegisterRequest(string Email, string Username, string Password);

    // UPDATED: Added DeviceId to match the payload sent by the desktop client
    public record LoginRequest(string Email, string Password, Guid DeviceId);

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _authService.RegisterAsync(
                request.Email,
                request.Username,
                request.Password,
                cancellationToken);

            return CreatedAtAction(nameof(Register), new { id = user.Id }, new { user.Id, user.Email, user.Username });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            // 1. Validate credentials using your existing logic
            var user = await _authService.LoginAsync(
                request.Email,
                request.Password,
                cancellationToken);

            // 2. Generate the secure JWT and Refresh Token
            string accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email);
            string refreshToken = _tokenService.GenerateRefreshToken();

            // Persist the refresh token tied to this user and device
            var refreshTokenEntity = SyncVault.Domain.User.RefreshToken.Create(user.Id, request.DeviceId, refreshToken, DateTime.UtcNow.AddDays(30));
            await _userRepository.AddRefreshTokenAsync(refreshTokenEntity, cancellationToken);

            // 3. Return the exact JSON structure the desktop client is waiting for
            return Ok(new
            {
                UserId = user.Id,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    public record RefreshRequest(string RefreshToken);

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request, CancellationToken cancellationToken)
    {
        var existing = await _userRepository.GetRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (existing == null || !existing.IsActive)
        {
            return Unauthorized(new { message = "Invalid or expired refresh token." });
        }

        // Generate new tokens and rotate the refresh token
        var user = await _userRepository.GetByIdAsync(existing.UserId, cancellationToken);
        if (user == null)
            return Unauthorized(new { message = "Invalid token user." });

        // Revoke old token
        await _userRepository.RevokeRefreshTokenAsync(existing.Token, cancellationToken);

        string newAccessToken = _tokenService.GenerateAccessToken(user.Id, user.Email);
        string newRefreshToken = _tokenService.GenerateRefreshToken();

        var newRt = SyncVault.Domain.User.RefreshToken.Create(user.Id, existing.DeviceId, newRefreshToken, DateTime.UtcNow.AddDays(30));
        await _userRepository.AddRefreshTokenAsync(newRt, cancellationToken);

        return Ok(new { AccessToken = newAccessToken, RefreshToken = newRefreshToken });
    }
}
