using MealPilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MealPilot.Infrastructure.Data.Configurations;

public class BillConfiguration : IEntityTypeConfiguration<Bill>
{
    public void Configure(EntityTypeBuilder<Bill> builder)
    {
        builder.ToTable("Bills",
            t =>
            {
                t.HasCheckConstraint("ck_bills_amount_positive",
                    "Amount > 0");
                t.HasCheckConstraint("ck_bills_status_valid",
                    "Status IN ('Approved', 'PendingApproval', 'Rejected')");
                t.HasCheckConstraint("ck_bills_vendor_nonempty",
                    "length(trim(VendorName)) > 0");
                t.HasCheckConstraint("ck_bills_actiontype_valid",
                    "ActionType IS NULL OR ActionType IN ('Manager', 'System')");
                t.HasCheckConstraint("ck_bills_receipt_filename_nonempty",
                    "length(trim(ReceiptFileName)) > 0");
                t.HasCheckConstraint("ck_bills_receipt_path_nonempty",
                    "length(trim(ReceiptStoragePath)) > 0");
            });

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(b => b.VendorName).IsRequired().HasMaxLength(300);
        builder.Property(b => b.Description).HasMaxLength(500);
        builder.Property(b => b.ManagerComments).HasMaxLength(500);
        builder.Property(b => b.ReceiptFileName).HasMaxLength(500).IsRequired();
        builder.Property(b => b.ReceiptStoragePath).HasMaxLength(500).IsRequired();

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(b => b.ActionType)
            .HasConversion<string?>()
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(b => b.ActionBy)
            .IsRequired(false);

        builder.HasOne(b => b.Employee)
            .WithMany(u => u.Bills)
            .HasForeignKey(b => b.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.ActionPerformer)
            .WithMany()
            .HasForeignKey(b => b.ActionBy)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(b => new { b.EmployeeId, b.DateOfExpense })
            .HasDatabaseName("idx_bills_employee_date");

        builder.HasIndex(b => b.Status)
            .HasDatabaseName("idx_bills_status");
    }
}
