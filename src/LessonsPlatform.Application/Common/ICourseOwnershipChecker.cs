namespace LessonsPlatform.Application.Common;

public interface ICourseOwnershipChecker
{
    Task<bool> IsOwnerAsync(Guid courseId, CancellationToken ct = default);
}
