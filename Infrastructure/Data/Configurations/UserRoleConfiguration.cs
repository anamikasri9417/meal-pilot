using MealPilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MealPilot.Infrastructure.Data.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles",
            t => t.HasCheckConstraint("ck_userroles_role_valid",
                "Role IN ('Employee', 'Manager')"));

        builder.HasKey(ur => new { ur.UserId, ur.Role });
        builder.Property(ur => ur.Role).IsRequired().HasMaxLength(50);

        builder.HasOne(ur => ur.User)
            .WithMany(u => u.Roles)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
