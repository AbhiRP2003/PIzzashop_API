using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations.Extensions;

public static class TimestampConfigurationExtensions
{
    public static void ConfigureTimestamps<TEntity>(this EntityTypeBuilder<TEntity> e)
        where TEntity : class
    {   
        
        e.Property("CreatedAt")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("created_at");

        e.Property("UpdatedAt")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp without time zone")
            .HasColumnName("updated_at");
    }
}
