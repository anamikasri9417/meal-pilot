using MealPilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MealPilot.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users",
            t =>
            {
                t.HasCheckConstraint("ck_users_name_nonempty",
                    "length(trim(Name)) > 0");
                t.HasCheckConstraint("ck_users_empcode_nonempty",
                    "length(trim(EmployeeCode)) > 0");
            });

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Name).IsRequired().HasMaxLength(200);
        builder.Property(u => u.EmployeeCode).IsRequired().HasMaxLength(20);

        builder.HasIndex(u => u.EmployeeCode)
            .IsUnique()
            .HasDatabaseName("idx_users_empcode_unique");
    }
}
