using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations;

public class StateConfiguration : IEntityTypeConfiguration<State>
{
    public void Configure(EntityTypeBuilder<State> e)
    {
        e.ToTable("states");

        e.HasKey(x => x.Id).HasName("states_pkey");

        e.Property(x => x.Id)
            .HasDefaultValueSql("uuid_generate_v4()")
            .HasColumnName("id");

        e.Property(x => x.StateName)
            .IsRequired()
            .HasMaxLength(150)
            .HasColumnName("state_name");

        e.Property(x => x.CountryId)
            .HasColumnName("country_id");

        e.HasIndex(x => new { x.CountryId, x.StateName })
            .IsUnique();

        e.HasOne(x => x.Country)
            .WithMany(x => x.States)
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        e.HasMany(x => x.Cities)
            .WithOne(x => x.State)
            .HasForeignKey(x => x.StateId)
            .OnDelete(DeleteBehavior.Restrict);

        e.HasMany(x => x.Users)
            .WithOne(x => x.State)
            .HasForeignKey(x => x.StateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
