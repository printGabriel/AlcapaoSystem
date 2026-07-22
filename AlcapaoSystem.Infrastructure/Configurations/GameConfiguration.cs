using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class GameConfiguration : BaseEntityConfiguration<Game>
{
    public override void Configure(EntityTypeBuilder<Game> builder)
    {
        base.Configure(builder);

        builder.ToTable("Games");

        builder.Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(g => g.Description)
            .HasMaxLength(1000);

        builder.Property(g => g.Author)
            .HasMaxLength(200);

        builder.Property(g => g.Publisher)
            .HasMaxLength(200);

        builder.Property(g => g.MinimumPlayers)
            .IsRequired();

        builder.Property(g => g.MaximumPlayers)
            .IsRequired();

        builder.Property(g => g.PlayingTimeMinutes)
            .IsRequired();

        builder.Property(g => g.ReleaseDate)
            .IsRequired();

        builder.Property(g => g.BGGId)
            .IsRequired(false);

        builder.HasIndex(g => g.Title);
        builder.HasIndex(g => g.BGGId).IsUnique();
    }
}