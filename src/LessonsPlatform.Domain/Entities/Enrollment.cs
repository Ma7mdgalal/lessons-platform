using LessonsPlatform.Domain.Common;

namespace LessonsPlatform.Domain.Entities;

public class Enrollment : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; private set; }

    public Course Course { get; set; } = null!;
    public ICollection<LessonProgress> Progress { get; set; } = new List<LessonProgress>();

    public void Complete()
    {
        CompletedAt ??= DateTime.UtcNow;
    }
}
