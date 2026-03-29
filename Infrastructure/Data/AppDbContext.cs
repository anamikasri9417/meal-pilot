using MealPilot.Domain.Entities;
using MealPilot.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MealPilot.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<User>     Users     => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Bill>     Bills     => Set<Bill>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var now = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var anamikaId = Guid.Parse("aaaaaaaa-0001-0001-0001-000000000001");
        var rahulId   = Guid.Parse("aaaaaaaa-0001-0001-0001-000000000002");
        var priyaId   = Guid.Parse("aaaaaaaa-0001-0001-0001-000000000003");
        var vikramId  = Guid.Parse("bbbbbbbb-0001-0001-0001-000000000001");

        modelBuilder.Entity<User>().HasData(
            new { Id = anamikaId, Name = "Anamika Srivastava", EmployeeCode = "EMP001", CreatedAt = now, UpdatedAt = now },
            new { Id = rahulId,   Name = "Rahul Sharma",       EmployeeCode = "EMP002", CreatedAt = now, UpdatedAt = now },
            new { Id = priyaId,   Name = "Priya Patel",        EmployeeCode = "EMP003", CreatedAt = now, UpdatedAt = now },
            new { Id = vikramId,  Name = "Vikram Singh",        EmployeeCode = "MGR001", CreatedAt = now, UpdatedAt = now }
        );

        modelBuilder.Entity<UserRole>().HasData(
            new { UserId = anamikaId, Role = "Employee" },
            new { UserId = rahulId,   Role = "Employee" },
            new { UserId = priyaId,   Role = "Employee" },
            new { UserId = vikramId,  Role = "Employee" },
            new { UserId = vikramId,  Role = "Manager" }
        );

        var vendors = new[] { "Dominos", "Zomato", "Swiggy", "Office Cafeteria", "Starbucks",
                              "Subway", "McDonalds", "Haldirams", "Pizza Hut", "Chai Point" };

        // Temporary seed: same placeholder receipt for every bill (image under wwwroot/uploads).
        const string seedReceiptStoragePath = "sample-receipt-seed.png";
        const string seedReceiptFileName    = "sample-receipt-seed.png";

        var bills = new List<object>();
        var baseDate = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        int billNum = 0;

        void AddBill(Guid empId, int dayOffset, decimal amount, string vendor, BillStatus status, string? desc = null, string? mgrComment = null)
        {
            billNum++;
            var created = now.AddDays(dayOffset).AddMinutes(billNum * 10);
            bills.Add(new
            {
                Id            = Guid.Parse($"cccccccc-0001-0001-0001-{billNum:D12}"),
                EmployeeId    = empId,
                DateOfExpense = baseDate.AddDays(dayOffset),
                Amount        = amount,
                VendorName    = vendor,
                Description   = desc,
                Status        = status,
                ManagerComments = mgrComment,
                ReceiptFileName    = seedReceiptFileName,
                ReceiptStoragePath = seedReceiptStoragePath,
                CreatedAt     = created,
                UpdatedAt     = created
            });
        }

        AddBill(anamikaId, 0,  120.50m, vendors[0], BillStatus.Approved, "Team lunch Monday");
        AddBill(anamikaId, 0,  350.00m, vendors[1], BillStatus.Approved, "Client meeting lunch");
        AddBill(anamikaId, 0,   85.00m, vendors[4], BillStatus.PendingApproval, "Coffee with design team");
        AddBill(anamikaId, 1,  200.00m, vendors[2], BillStatus.Approved);
        AddBill(anamikaId, 1,  310.00m, vendors[3], BillStatus.PendingApproval, "Sprint review catering");
        AddBill(anamikaId, 2,  150.00m, vendors[5], BillStatus.Approved);
        AddBill(anamikaId, 2,  420.00m, vendors[6], BillStatus.Rejected, "Team outing burgers", "Receipt not legible");
        AddBill(anamikaId, 3,   95.00m, vendors[9], BillStatus.Approved, "Morning chai run");
        AddBill(anamikaId, 3,  275.00m, vendors[7], BillStatus.Approved, "Snacks for retrospective");
        AddBill(anamikaId, 4,  180.00m, vendors[8], BillStatus.PendingApproval, "Pizza Friday");
        AddBill(anamikaId, 5,  130.00m, vendors[0], BillStatus.Approved);
        AddBill(anamikaId, 5,  450.00m, vendors[1], BillStatus.Rejected, "Dinner with vendor", "Not within meal hours");
        AddBill(anamikaId, 6,   60.00m, vendors[9], BillStatus.Approved, "Chai and biscuits");
        AddBill(anamikaId, 6,  220.00m, vendors[2], BillStatus.Approved);
        AddBill(anamikaId, 7,  340.00m, vendors[3], BillStatus.PendingApproval, "Stakeholder lunch");
        AddBill(anamikaId, 8,  190.00m, vendors[5], BillStatus.Approved);
        AddBill(anamikaId, 9,  110.00m, vendors[4], BillStatus.Approved, "Coffee with PM");
        AddBill(anamikaId, 10, 380.00m, vendors[7], BillStatus.PendingApproval, "Diwali celebration snacks");

        AddBill(rahulId, 0,  250.00m, vendors[2], BillStatus.Approved, "Lunch delivery");
        AddBill(rahulId, 0,  310.00m, vendors[0], BillStatus.PendingApproval, "Team dinner");
        AddBill(rahulId, 1,  175.00m, vendors[3], BillStatus.Approved);
        AddBill(rahulId, 2,  490.00m, vendors[1], BillStatus.Rejected, "Weekend brunch", "Weekend meals not covered");
        AddBill(rahulId, 3,   80.00m, vendors[9], BillStatus.Approved, "Tea break");
        AddBill(rahulId, 4,  260.00m, vendors[5], BillStatus.Approved);
        AddBill(rahulId, 5,  330.00m, vendors[6], BillStatus.PendingApproval, "Client lunch");
        AddBill(rahulId, 6,  145.00m, vendors[8], BillStatus.Approved);
        AddBill(rahulId, 7,  200.00m, vendors[4], BillStatus.Approved, "Coffee meeting");
        AddBill(rahulId, 8,  410.00m, vendors[7], BillStatus.PendingApproval, "Farewell party snacks");
        AddBill(rahulId, 9,   95.00m, vendors[9], BillStatus.Approved);
        AddBill(rahulId, 10, 170.00m, vendors[0], BillStatus.Approved);

        AddBill(priyaId, 0,  300.00m, vendors[1], BillStatus.Approved, "Design review lunch");
        AddBill(priyaId, 1,  210.00m, vendors[3], BillStatus.PendingApproval);
        AddBill(priyaId, 2,  150.00m, vendors[5], BillStatus.Approved);
        AddBill(priyaId, 3,  440.00m, vendors[2], BillStatus.Rejected, "Late night order", "Outside meal hours policy");
        AddBill(priyaId, 4,   75.00m, vendors[9], BillStatus.Approved, "Morning chai");
        AddBill(priyaId, 5,  280.00m, vendors[0], BillStatus.Approved);
        AddBill(priyaId, 6,  360.00m, vendors[8], BillStatus.PendingApproval, "Pizza for workshop");
        AddBill(priyaId, 7,  125.00m, vendors[4], BillStatus.Approved);
        AddBill(priyaId, 8,  195.00m, vendors[6], BillStatus.Approved);
        AddBill(priyaId, 9,  500.00m, vendors[7], BillStatus.PendingApproval, "Annual team dinner");

        modelBuilder.Entity<Bill>().HasData(bills.ToArray());
    }
}
