using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class GameCopyConfiguration : BaseEntityConfiguration<GameCopy>
{
    public override void Configure(EntityTypeBuilder<GameCopy> builder)
    {
        base.Configure(builder);

        builder.ToTable("GameCopies");

        builder.Property(gc => gc.GameId)
            .IsRequired();

        builder.Property(gc => gc.SerialNumber)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(gc => gc.Condition)
            .IsRequired();

        builder.Property(gc => gc.Status)
            .IsRequired();

        builder.HasOne(gc => gc.Game)
            .WithMany(g => g.GameCopies)
            .HasForeignKey(gc => gc.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(gc => gc.GameId);
        builder.HasIndex(gc => gc.SerialNumber).IsUnique();
    }
}