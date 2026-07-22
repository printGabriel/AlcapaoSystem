using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class FoodOrderItemConfiguration : IEntityTypeConfiguration<FoodOrderItem>
{
    public void Configure(EntityTypeBuilder<FoodOrderItem> builder)
    {
        builder.ToTable("FoodOrderItems");

        builder.HasKey(foi => foi.Id).HasName("Pk_FoodOrderItems");

        builder.Property(foi => foi.FoodOrderId)
            .IsRequired();

        builder.Property(foi => foi.ProductId)
            .IsRequired();

        builder.Property(foi => foi.Quantity)
            .IsRequired();

        builder.Property(foi => foi.UnitPrice)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.HasOne(foi => foi.FoodOrder)
            .WithMany(fo => fo.FoodOrderItems)
            .HasForeignKey(foi => foi.FoodOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(foi => foi.Product)
            .WithMany(p => p.FoodOrderItems)
            .HasForeignKey(foi => foi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(foi => foi.FoodOrderId);
        builder.HasIndex(foi => foi.ProductId);
    }
}