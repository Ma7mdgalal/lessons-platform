namespace LessonsPlatform.Application.Authentication;

public interface ITokenService
{
    TokenResult CreateAccessToken(TokenRequest request);
}