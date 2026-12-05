using LessonsPlatform.Domain.Common;

namespace LessonsPlatform.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty; // URL-friendly version of the name

    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
