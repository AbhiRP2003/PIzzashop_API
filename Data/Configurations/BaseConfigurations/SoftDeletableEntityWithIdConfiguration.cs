using Domain.BaseEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations.BaseConfigurations;

public class SoftDeletableEntityWithIdConfiguration<TEntity, TKey> : SoftDeletableEntityConfiguration<TEntity, TKey>
    where TEntity : SoftDeletableEntity<TKey>
{
    public override void Configure(EntityTypeBuilder<TEntity> e)
    {
        base.Configure(e);

        e.HasKey(x => x.Id);
        e.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();
    }
}
