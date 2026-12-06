namespace LessonsPlatform.Application.Authentication;

public record TokenRequest(Guid UserId, string Email, string DisplayName, IReadOnlyList<string> Roles);
