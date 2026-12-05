using Microsoft.EntityFrameworkCore;
using LessonsPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;



namespace LessonsPlatform.Infrastructure.Persistence.Configurations;

public class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.HasIndex(x => new { x.CourseId, x.Order }).IsUnique();
    }
}
