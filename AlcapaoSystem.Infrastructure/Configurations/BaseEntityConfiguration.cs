using AlcapaoSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlcapaoSystem.Infrastructure.Configurations
{
    internal abstract class BaseEntityConfiguration<TEntity>
        : IEntityTypeConfiguration<TEntity>
        where TEntity : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedDate).IsRequired();

            builder.Property(e => e.CreatedByUserId).IsRequired(false);

            builder.Property(e => e.UpdatedDate).IsRequired(false);

            builder.Property(e => e.UpdatedByUserId).IsRequired(false);

            builder.Property(e => e.IsActive).IsRequired();
        }
    }
}
