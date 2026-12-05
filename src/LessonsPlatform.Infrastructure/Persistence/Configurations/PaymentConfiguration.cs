using LessonsPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LessonsPlatform.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Provider).HasMaxLength(50).IsRequired();
        b.Property(x => x.ProviderRef).HasMaxLength(100);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

        // لسه مدفعتش: ProviderRef فاضي، فبنستثنيه من الـ unique index
        b.HasIndex(x => x.ProviderRef).IsUnique().HasFilter("[ProviderRef] <> ''");

        b.HasOne(x => x.Order)
            .WithOne(o => o.Payment)
            .HasForeignKey<Payment>(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
