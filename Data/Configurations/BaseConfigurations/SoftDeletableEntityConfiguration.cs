using Domain.BaseEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations.BaseConfigurations;

public class SoftDeletableEntityConfiguration<TEntity, TKey> : BaseEntityConfiguration<TEntity, TKey>
    where TEntity : SoftDeletableEntity<TKey>
{
    public override void Configure(EntityTypeBuilder<TEntity> e)
    {
        base.Configure(e);

        e.Property(x => x.IsDeleted)
            .HasDefaultValue(false)
            .HasColumnName("is_deleted");

        e.Property(x => x.DeletedBy)
            .HasColumnName("deleted_by");

        e.Property(x => x.DeletedAt)
            .HasColumnName("deleted_at");
    }
}
