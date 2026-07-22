using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class FoodOrderConfiguration : BaseEntityConfiguration<FoodOrder>
{
    public override void Configure(EntityTypeBuilder<FoodOrder> builder)
    {
        base.Configure(builder);

        builder.ToTable("FoodOrders");

        builder.Property(fo => fo.CustomerId)
            .IsRequired();

        builder.Property(fo => fo.StoreSessionId)
            .IsRequired();

        builder.Property(fo => fo.TotalPrice)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.HasOne(fo => fo.Customer)
            .WithMany(c => c.FoodOrders)
            .HasForeignKey(fo => fo.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(fo => fo.StoreSession)
            .WithMany(ss => ss.FoodOrders)
            .HasForeignKey(fo => fo.StoreSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(fo => fo.CustomerId);
        builder.HasIndex(fo => fo.StoreSessionId);
    }
}