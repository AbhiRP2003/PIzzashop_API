using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations.Extensions;

public static class SoftDeleteConfigurationExtensions
{
    public static void ConfigureSoftDelete<TEntity>(this EntityTypeBuilder<TEntity> e)
        where TEntity : class
    {
        e.Property("IsDeleted")
            .HasDefaultValue(false)
            .HasColumnName("is_deleted");

        e.Property("DeletedBy")
            .HasColumnName("deleted_by");

        e.Property("DeletedAt")
            .HasColumnName("deleted_at");
    }
}

