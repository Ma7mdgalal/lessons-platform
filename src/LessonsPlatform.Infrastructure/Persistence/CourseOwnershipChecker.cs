using LessonsPlatform.Application.Common;
using Microsoft.EntityFrameworkCore;



namespace LessonsPlatform.Infrastructure.Persistence;

public sealed class CourseOwnershipChecker : ICourseOwnershipChecker
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public CourseOwnershipChecker(AppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public Task<bool> IsOwnerAsync(Guid courseId, CancellationToken ct = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null) return Task.FromResult(false);

        return _db.Courses.AnyAsync(c => c.Id == courseId && c.InstructorId == userId, ct);
    }
}
