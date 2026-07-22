using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class SessionPlanConfiguration : BaseEntityConfiguration<SessionPlan>
{
    public override void Configure(EntityTypeBuilder<SessionPlan> builder)
    {
        base.Configure(builder);

        builder.ToTable("SessionPlans");

        builder.Property(sp => sp.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(sp => sp.DurationHours)
            .IsRequired();

        builder.Property(sp => sp.Price)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.HasIndex(sp => sp.Name).IsUnique();
    }
}