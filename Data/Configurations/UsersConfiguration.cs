using Data.Configurations.Extensions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations;

public class UsersConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> e)
    {
        e.ToTable("users");

        e.HasKey(x => x.Id).HasName("users_pkey");

        e.Property(x => x.Id)
            .HasDefaultValueSql("uuid_generate_v4()")
            .HasColumnName("id");

        e.ConfigureSoftDelete();

        e.Property(x => x.Username)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnName("username");

        e.Property(u => u.Password)
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnName("password");

        e.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnName("email");

        e.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("first_name");

        e.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("last_name");

        e.Property(u => u.Phone)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("phone");

        // --------------------
        // Optional fields
        // --------------------
        e.Property(u => u.ProfileImage)
            .HasMaxLength(500)
            .HasColumnName("profile_image");

        e.Property(u => u.Address)
            .HasMaxLength(500)
            .HasColumnName("address");

        e.Property(u => u.ZipCode)
            .HasMaxLength(20)
            .HasColumnName("zipcode");

        e.Property(u => u.ResetPasswordToken)
            .HasMaxLength(500)
            .HasColumnName("reset_password_token");

        // --------------------
        // 
        // --------------------

        e.Property(u => u.CreatedBy)
            .HasColumnName("created_by");

        e.Property(u => u.UpdatedBy)
           .HasColumnName("updated_by");

        // --------------------
        // Soft delete & status
        // --------------------
        e.Property(u => u.IsActive)
            .HasDefaultValue(true);

        e.Property(u => u.IsDeleted)
            .HasDefaultValue(false);

        // --------------------
        // Indexes
        // --------------------
        e.HasIndex(u => u.Email)
            .IsUnique();

        e.HasIndex(u => u.Username)
            .IsUnique();

        // --------------------
        // Relationships
        // --------------------
        e.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        e.HasOne(u => u.Country)
            .WithMany(c => c.Users)
            .HasForeignKey(u => u.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        e.HasOne(u => u.State)
            .WithMany(s => s.Users)
            .HasForeignKey(u => u.StateId)
            .OnDelete(DeleteBehavior.Restrict);

        e.HasOne(u => u.City)
            .WithMany(c => c.Users)
            .HasForeignKey(u => u.CityId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}