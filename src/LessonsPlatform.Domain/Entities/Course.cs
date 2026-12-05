using LessonsPlatform.Domain.Common;
using LessonsPlatform.Domain.Enums;

namespace LessonsPlatform.Domain.Entities;

public class Course : BaseEntity
{
    public Guid InstructorId { get; set; }
    public Guid CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public CourseLevel Level { get; set; } = CourseLevel.Beginner;
    public CourseStatus Status { get; private set; } = CourseStatus.Draft;
    public string? RejectionReason { get; private set; }
    public string? ThumbnailKey { get; set; }

    public Category Category { get; set; } = null!;
    public ICollection<Section> Sections { get; set; } = new List<Section>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public void SubmitForReview()
    {
        if (Status != CourseStatus.Draft)
            throw new DomainException("Only a draft course can be submitted for review.");
        if (string.IsNullOrWhiteSpace(Title))
            throw new DomainException("A course needs a title before review.");
        if (Sections.Count == 0 || Sections.All(s => s.Lessons.Count == 0))
            throw new DomainException("A course needs at least one lesson before review.");

        Status = CourseStatus.PendingReview;
    }

    public void Approve()
    {
        if (Status != CourseStatus.PendingReview)
            throw new DomainException("Only a course pending review can be approved.");

        Status = CourseStatus.Published;
        RejectionReason = null;
    }

    public void Reject(string reason)
    {
        if (Status != CourseStatus.PendingReview)
            throw new DomainException("Only a course pending review can be rejected.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("A rejection needs a reason.");

        Status = CourseStatus.Unpublished;
        RejectionReason = reason;
    }
}