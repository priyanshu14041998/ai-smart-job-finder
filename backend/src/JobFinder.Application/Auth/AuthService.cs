using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Domain.Constants;
using JobFinder.Domain.Entities;

namespace JobFinder.Application.Auth;

public interface IAuthService
{
    Task<AuthSession> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthSession> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResponse> RefreshAsync(string? refreshToken, CancellationToken ct = default);
    Task LogoutAsync(string? refreshToken, CancellationToken ct = default);
    Task<UserDto> GetCurrentUserAsync(int userId, CancellationToken ct = default);
}

public class AuthService(
    IUserRepository users,
    IRoleRepository roles,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokens,
    TimeProvider clock) : IAuthService
{
    private static string? _dummyHash;

    private DateTime UtcNow => clock.GetUtcNow().UtcDateTime;

    public async Task<AuthSession> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);
        if (await users.EmailExistsAsync(email, ct))
            throw new ConflictException("An account with this email already exists.");

        // Self-registration always yields the User role; admins are only created by the seeder.
        var role = await roles.GetByNameAsync(RoleNames.User, ct)
            ?? throw new InvalidOperationException("The User role is missing. Have the migrations been applied?");

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            LastLoginAtUtc = UtcNow,
            Profile = new UserProfile(),
        };
        user.UserRoles.Add(new UserRole { Role = role, AssignedAtUtc = UtcNow });
        users.Add(user);

        return await StartSessionAsync(user, ct);
    }

    public async Task<AuthSession> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await users.GetByEmailWithRolesAsync(NormalizeEmail(request.Email), ct);

        // Hash even when the user is unknown, so response time does not reveal which emails exist.
        var hash = user?.PasswordHash ?? (_dummyHash ??= passwordHasher.Hash(Guid.NewGuid().ToString()));
        if (!passwordHasher.Verify(hash, request.Password) || user is null)
            throw new UnauthorizedException("Incorrect email or password.");

        if (!user.IsActive)
            throw new ForbiddenException("This account has been deactivated. Please contact the administrator.");

        user.LastLoginAtUtc = UtcNow;
        return await StartSessionAsync(user, ct);
    }

    public async Task<AuthResponse> RefreshAsync(string? refreshToken, CancellationToken ct = default)
    {
        var stored = string.IsNullOrEmpty(refreshToken)
            ? null
            : await refreshTokens.GetByHashAsync(tokens.HashRefreshToken(refreshToken), ct);

        if (stored is null || !stored.IsActiveAt(UtcNow) || !stored.User.IsActive)
            throw new UnauthorizedException("Your session has expired. Please sign in again.");

        return CreateResponse(stored.User);
    }

    public async Task LogoutAsync(string? refreshToken, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(refreshToken)) return;

        var stored = await refreshTokens.GetByHashAsync(tokens.HashRefreshToken(refreshToken), ct);
        if (stored is null || stored.RevokedAtUtc is not null) return;

        stored.RevokedAtUtc = UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<UserDto> GetCurrentUserAsync(int userId, CancellationToken ct = default) =>
        UserDto.From(await users.GetByIdWithRolesAsync(userId, ct) ?? throw new NotFoundException("User not found."));

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private async Task<AuthSession> StartSessionAsync(User user, CancellationToken ct)
    {
        var refresh = tokens.CreateRefreshToken();
        refreshTokens.Add(new RefreshToken
        {
            User = user,
            TokenHash = refresh.Hash,
            CreatedAtUtc = UtcNow,
            ExpiresAtUtc = refresh.ExpiresAtUtc,
        });

        // Save first: a newly registered user has no Id to put in the access token until then.
        await unitOfWork.SaveChangesAsync(ct);
        return new AuthSession(CreateResponse(user), refresh.Value, refresh.ExpiresAtUtc);
    }

    private AuthResponse CreateResponse(User user)
    {
        var dto = UserDto.From(user);
        var access = tokens.CreateAccessToken(user, dto.Roles);
        return new AuthResponse(access.Value, access.ExpiresAtUtc, dto);
    }
}
