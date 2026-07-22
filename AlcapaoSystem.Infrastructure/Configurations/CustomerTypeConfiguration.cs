using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class CustomerTypeConfiguration : BaseEntityConfiguration<CustomerType>
{
    public override void Configure(EntityTypeBuilder<CustomerType> builder)
    {
        base.Configure(builder);

        builder.ToTable("CustomerTypes");

        builder.Property(ct => ct.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ct => ct.DiscountPercentage)
            .HasPrecision(5, 2);

        builder.Property(ct => ct.MonthlyPrice)
            .HasPrecision(10, 2);

        builder.Property(ct => ct.CanReserveGames)
            .IsRequired();

        builder.Property(ct => ct.CanPlayVIPTables)
            .IsRequired();

        builder.HasIndex(ct => ct.Name).IsUnique();
    }
}