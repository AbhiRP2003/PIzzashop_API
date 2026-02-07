using Data.Configurations.Extensions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> e)
    {
        e.ToTable("user_roles");

        e.HasKey(x => x.Id).HasName("user_roles_pkey");

        e.Property(x => x.Id)
            .HasDefaultValueSql("uuid_generate_v4()")
            .HasColumnName("id");

        e.Property(x => x.RoleName)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("role_name");

        e.HasMany(x => x.Users)
            .WithOne(x => x.Role)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        e.ConfigureTimestamps();
    }
}
