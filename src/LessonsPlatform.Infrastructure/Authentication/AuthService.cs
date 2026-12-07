using System.Security.Cryptography;
using System.Text;
using LessonsPlatform.Application.Authentication;
using LessonsPlatform.Infrastructure.Identity;
using LessonsPlatform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LessonsPlatform.Infrastructure.Authentication;

public class AuthService : IAuthService
{
    private const int RefreshTokenDays = 7;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly AppDbContext _db;

    public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService, AppDbContext db)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _db = db;
    }

// Register Service > Validate user input > Create user > Assign role > Issue token
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            DisplayName = request.DisplayName
        };

        var created = await _userManager.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            throw new InvalidOperationException(string.Join("; ", created.Errors.Select(e => e.Description)));

        var roleResult = await _userManager.AddToRoleAsync(user, "Student");
        if (!roleResult.Succeeded)
            throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(e => e.Description)));

        return await IssueAsync(user);
    }

// Login Service > Validate user input > Check password > Issue token
    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !user.IsActive)
            return null;

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
            return null;

        return await IssueAsync(user);
    }


// Refresh Service > Validate refresh token > Issue new token
    public async Task<AuthResponse?> RefreshAsync(string refreshToken)
    {
        var hash = Hash(refreshToken);

        var stored = await _db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (stored is null || !stored.IsActive || !stored.User.IsActive)
            return null;

        stored.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return await IssueAsync(stored.User);
    }

// Logout Service > Validate refresh token > Revoke token
    public async Task LogoutAsync(string refreshToken)
    {
        var hash = Hash(refreshToken);

        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash);
        if (stored is null || stored.RevokedAt is not null)
            return;

        stored.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

// Issue Token Service > Generate access token > Generate refresh token > Store refresh token > Return tokens
    private async Task<AuthResponse> IssueAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var tokenRequest = new TokenRequest(user.Id, user.Email!, user.DisplayName, roles.ToList());
        var access = _tokenService.CreateAccessToken(tokenRequest);

        var refreshToken = GenerateToken();

        _db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = Hash(refreshToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenDays)
        });

        await _db.SaveChangesAsync();

        return new AuthResponse(access.AccessToken, access.ExpiresAt, refreshToken);
    }


// Generate a secure random token

    private static string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes);
    }

// Hash the token using SHA256
    private static string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}