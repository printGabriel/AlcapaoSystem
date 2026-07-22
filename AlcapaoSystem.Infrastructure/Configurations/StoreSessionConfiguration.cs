using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class StoreSessionConfiguration : IEntityTypeConfiguration<StoreSession>
{
    public void Configure(EntityTypeBuilder<StoreSession> builder)
    {
        builder.ToTable("StoreSessions");

        builder.Property(ss => ss.CustomerId)
            .IsRequired();

        builder.Property(ss => ss.SessionPlanId)
            .IsRequired();

        builder.Property(ss => ss.Checkin)
            .IsRequired();

        builder.Property(ss => ss.Checkout)
            .IsRequired();

        builder.Property(ss => ss.Status)
            .IsRequired();

        builder.Property(ss => ss.SessionPrice)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.HasOne(ss => ss.Customer)
            .WithMany(c => c.StoreSessions)
            .HasForeignKey(ss => ss.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.SessionPlan)
            .WithMany()
            .HasForeignKey(ss => ss.SessionPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ss => ss.CustomerId);
        builder.HasIndex(ss => ss.SessionPlanId);
    }
}