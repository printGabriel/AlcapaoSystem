using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class FineConfiguration : BaseEntityConfiguration<Fine>
{
    public override void Configure(EntityTypeBuilder<Fine> builder)
    {
        base.Configure(builder);

        builder.ToTable("Fines");

        builder.Property(f => f.GameOrderId)
            .IsRequired();

        builder.Property(f => f.DaysLate)
            .IsRequired();

        builder.Property(f => f.Amount)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.HasOne(f => f.GameOrder)
            .WithOne(go => go.Fine)
            .HasForeignKey<Fine>(f => f.GameOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(f => f.GameOrderId).IsUnique();
    }
}