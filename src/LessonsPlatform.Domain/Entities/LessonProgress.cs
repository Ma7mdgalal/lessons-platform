using LessonsPlatform.Domain.Common;

namespace LessonsPlatform.Domain.Entities;

public class LessonProgress : BaseEntity
{
    public Guid EnrollmentId { get; set; }
    public Guid LessonId { get; set; }
    public DateTime? CompletedAt { get; private set; }
    public int LastPositionSec { get; private set; }

    public Enrollment Enrollment { get; set; } = null!;

    public void UpdatePosition(int seconds)
    {
        if (seconds < 0)
            throw new DomainException("Position cannot be negative.");

        LastPositionSec = seconds;
    }

    public void MarkCompleted()
    {
        CompletedAt ??= DateTime.UtcNow;
    }
}