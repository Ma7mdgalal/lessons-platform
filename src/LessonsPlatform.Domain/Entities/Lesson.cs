using LessonsPlatform.Domain.Common;

namespace LessonsPlatform.Domain.Entities;

public class Lesson : BaseEntity
{
    public Guid SectionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Order { get; set; }
    public string? VideoObjectKey { get; private set; }
    public int DurationSec { get; private set; }
    public bool IsPreview { get; set; }

    public Section Section { get; set; } = null!;
    public ICollection<LessonProgress> Progress { get; set; } = new List<LessonProgress>();

    public void AttachVideo(string objectKey, int durationSec)
    {
        if (string.IsNullOrWhiteSpace(objectKey))
            throw new DomainException("Object key is required.");
        if (durationSec <= 0)
            throw new DomainException("Duration must be positive.");

        VideoObjectKey = objectKey;
        DurationSec = durationSec;
    }
}
