using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class GameReservationConfiguration : BaseEntityConfiguration<GameReservation>
{
    public override void Configure(EntityTypeBuilder<GameReservation> builder)
    {
        base.Configure(builder);

        builder.ToTable("GameReservations");

        builder.Property(gr => gr.CustomerId)
            .IsRequired();

        builder.Property(gr => gr.GameId)
            .IsRequired();

        builder.Property(gr => gr.ReservationDate)
            .IsRequired();

        builder.Property(gr => gr.ExpirationDate)
            .IsRequired();

        builder.Property(gr => gr.Status)
            .IsRequired();

        builder.HasOne(gr => gr.Customer)
            .WithMany(c => c.GameReservations)
            .HasForeignKey(gr => gr.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(gr => gr.Game)
            .WithMany(g => g.GameReservations)
            .HasForeignKey(gr => gr.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(gr => gr.CustomerId);
        builder.HasIndex(gr => gr.GameId);
    }
}