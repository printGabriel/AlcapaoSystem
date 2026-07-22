using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class PhoneConfiguration : IEntityTypeConfiguration<Phone>
{
    public void Configure(EntityTypeBuilder<Phone> builder)
    {
        builder.ToTable("Phones");

        builder.HasKey(p => p.Id).HasName("Pk_Phones");

        builder.Property(p => p.UserId)
            .IsRequired();

        builder.Property(p => p.CountryCode)
            .IsRequired();

        builder.Property(p => p.AreaCode)
            .IsRequired();

        builder.Property(p => p.Number)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.Type)
            .IsRequired();

        builder.Property(p => p.IsPrimary)
            .IsRequired();

        builder.Property(p => p.IsWhatsApp)
            .IsRequired();

        builder.HasOne(p => p.User)
            .WithMany(u => u.Phones)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.UserId);
    }
}