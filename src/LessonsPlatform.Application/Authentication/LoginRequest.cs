namespace LessonsPlatform.Application.Authentication;

public record LoginRequest(string Email, string Password);

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<AuthResponse?> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}