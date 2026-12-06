namespace LessonsPlatform.Application.Authentication;

public record TokenResult(string AccessToken, DateTime ExpiresAt);
