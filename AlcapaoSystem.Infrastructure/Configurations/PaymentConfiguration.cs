using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class PaymentConfiguration : BaseEntityConfiguration<Payment>
{
    public override void Configure(EntityTypeBuilder<Payment> builder)
    {
        base.Configure(builder);

        builder.ToTable("Payments");

        builder.Property(p => p.CustomerId)
            .IsRequired();

        builder.Property(p => p.GameOrderId);

        builder.Property(p => p.FoodOrderId);

        builder.Property(p => p.StoreSessionId);

        builder.Property(p => p.FineId);

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(p => p.PaymentMethod)
            .IsRequired();

        builder.Property(p => p.ExternalTransactionId)
            .HasMaxLength(300);

        builder.Property(p => p.PaymentDate)
            .IsRequired();

        builder.HasOne(p => p.Customer)
            .WithMany(c => c.Payments)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.GameOrder)
            .WithOne(go => go.Payment)
            .HasForeignKey<Payment>(p => p.GameOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.StoreSession)
            .WithMany(ss => ss.Payments)
            .HasForeignKey(p => p.StoreSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Fine)
            .WithOne(f => f.Payment)
            .HasForeignKey<Payment>(p => p.FineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.FoodOrder)
            .WithOne(fo => fo.Payment)
            .HasForeignKey<Payment>(p => p.FoodOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.CustomerId);
        builder.HasIndex(p => p.GameOrderId);
        builder.HasIndex(p => p.FoodOrderId);
        builder.HasIndex(p => p.StoreSessionId);
        builder.HasIndex(p => p.FineId);
        builder.HasIndex(p => p.ExternalTransactionId);
    }
}