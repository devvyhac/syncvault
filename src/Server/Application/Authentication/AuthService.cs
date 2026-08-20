using SyncVault.Domain.User;

namespace SyncVault.Application.Authentication;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<User> RegisterAsync(string email, string username, string rawPassword, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            throw new InvalidOperationException($"A user with email '{email}' already exists.");
        }

        var passwordHash = _passwordHasher.Hash(rawPassword);

        var user = User.Create(email, username, passwordHash);

        await _userRepository.AddAsync(user, cancellationToken);

        return user;
    }

    public async Task<User> LoginAsync(string email, string rawPassword, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        // Verify password hash
        if (!_passwordHasher.Verify(user.PasswordHash, rawPassword))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        user.RecordLogin();

        await _userRepository.UpdateAsync(user, cancellationToken);

        return user;
    }

    public async Task VerifyEmailAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID '{userId}' was not found.");
        }

        user.VerifyEmail();

        await _userRepository.UpdateAsync(user, cancellationToken);
    }
}
