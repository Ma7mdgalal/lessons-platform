namespace LessonsPlatform.Application.Authentication;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "LessonsPlatform";
    public string Audience { get; set; } = "LessonsPlatformClient";
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}
