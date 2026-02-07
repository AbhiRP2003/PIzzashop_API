using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> e)
    {
        e.ToTable("countries");

        e.HasKey(x => x.Id).HasName("countries_pkey");

        e.Property(x => x.Id)
            .HasDefaultValueSql("uuid_generate_v4()")
            .HasColumnName("id");

        e.Property(x => x.CountryName)
            .IsRequired()
            .HasMaxLength(150)
            .HasColumnName("country_name");

        e.HasIndex(x => x.CountryName)
            .IsUnique();

        e.HasMany(x => x.States)
            .WithOne(x => x.Country)
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        e.HasMany(x => x.Users)
            .WithOne(x => x.Country)
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
