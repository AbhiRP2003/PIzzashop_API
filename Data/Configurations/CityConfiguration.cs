using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> e)
    {
        e.ToTable("cities");

        e.HasKey(x => x.Id).HasName("cities_pkey");

        e.Property(x => x.Id)
            .HasDefaultValueSql("uuid_generate_v4()")
            .HasColumnName("id");

        e.Property(x => x.CityName)
            .IsRequired()
            .HasMaxLength(150)
            .HasColumnName("city_name");

        e.Property(x => x.StateId)
            .HasColumnName("state_id");

        e.HasIndex(x => new { x.StateId, x.CityName })
            .IsUnique();

        e.HasOne(x => x.State)
            .WithMany(x => x.Cities)
            .HasForeignKey(x => x.StateId)
            .OnDelete(DeleteBehavior.Restrict);

        e.HasMany(x => x.Users)
            .WithOne(x => x.City)
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
