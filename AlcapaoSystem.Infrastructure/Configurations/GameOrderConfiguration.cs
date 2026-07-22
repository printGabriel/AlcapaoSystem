using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class GameOrderConfiguration : BaseEntityConfiguration<GameOrder>
{
    public override void Configure(EntityTypeBuilder<GameOrder> builder)
    {
        base.Configure(builder);

        builder.ToTable("GameOrders");

        builder.Property(go => go.CustomerId)
            .IsRequired();

        builder.Property(go => go.GameCopyId)
            .IsRequired();

        builder.Property(go => go.RentalDate)
            .IsRequired();

        builder.Property(go => go.DueDate)
            .IsRequired();

        builder.Property(go => go.ReturnDate);

        builder.Property(go => go.RenewCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(go => go.TotalPrice)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(go => go.Status)
            .IsRequired();

        builder.HasOne(go => go.GameCopy)
            .WithMany(gc => gc.GameOrders)
            .HasForeignKey(go => go.GameCopyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(go => go.Customer)
            .WithMany(c => c.GameOrders)
            .HasForeignKey(go => go.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(go => go.CustomerId);
        builder.HasIndex(go => go.GameCopyId);
    }
}