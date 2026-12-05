using LessonsPlatform.Domain.Common;

namespace LessonsPlatform.Domain.Entities;

public class Review : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public byte Rating { get; private set; }
    public string? Comment { get; set; }

    public Course Course { get; set; } = null!;

    public static Review Create(Guid userId, Guid courseId, byte rating, string? comment)
    {
        if (rating is < 1 or > 5)
            throw new DomainException("Rating must be between 1 and 5.");

        return new Review { UserId = userId, CourseId = courseId, Rating = rating, Comment = comment };
    }
}