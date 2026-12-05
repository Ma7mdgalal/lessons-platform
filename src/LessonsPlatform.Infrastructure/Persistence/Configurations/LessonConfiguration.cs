using LessonsPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LessonsPlatform.Infrastructure.Persistence.Configurations;

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.VideoObjectKey).HasMaxLength(300);
        b.HasIndex(x => new { x.SectionId, x.Order }).IsUnique();

        b.HasMany(x => x.Progress)
            .WithOne()
            .HasForeignKey(p => p.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
