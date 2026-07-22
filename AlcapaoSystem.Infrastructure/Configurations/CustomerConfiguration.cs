using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlcapaoSystem.Domain.Entities;

namespace AlcapaoSystem.Infrastructure.Configurations;

internal sealed class CustomerConfiguration : BaseEntityConfiguration<Customer>
{
    public override void Configure(EntityTypeBuilder<Customer> builder)
    {
        base.Configure(builder);

        builder.ToTable("Customers");

        builder.Property(c => c.UserId)
            .IsRequired();

        builder.Property(c => c.CustomerTypeId)
            .IsRequired();

        builder.HasOne(c => c.User)
            .WithOne(u => u.Customer)
            .HasForeignKey<Customer>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.CustomerType)
            .WithMany(ct => ct.Customers)
            .HasForeignKey(c => c.CustomerTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.UserId).IsUnique();
        builder.HasIndex(c => c.CustomerTypeId);
    }
}