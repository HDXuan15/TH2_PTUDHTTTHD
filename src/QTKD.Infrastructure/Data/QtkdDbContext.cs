using Microsoft.EntityFrameworkCore;
using QTKD.Core.Entities;

namespace QTKD.Infrastructure.Data;

public class QtkdDbContext : DbContext
{
    public QtkdDbContext(DbContextOptions<QtkdDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<PriceList> PriceLists => Set<PriceList>();
    public DbSet<PriceItem> PriceItems => Set<PriceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cấu hình bảng Customer
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);

            // Quan hệ 1 - N với Contract
            entity.HasMany(e => e.Contracts)
                  .WithOne(e => e.Customer)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Cấu hình bảng Contract
        modelBuilder.Entity<Contract>(entity =>
        {
            entity.ToTable("Contracts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ContractNo).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.StartDate).HasColumnType("timestamp with time zone");
            entity.Property(e => e.EndDate).HasColumnType("timestamp with time zone");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.AttachmentUrl).HasMaxLength(500);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        });

        // Cấu hình bảng PriceList
        modelBuilder.Entity<PriceList>(entity =>
        {
            entity.ToTable("PriceLists");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.EffectiveDate).HasColumnType("timestamp with time zone");

            // Quan hệ 1 - N với PriceItem
            entity.HasMany(e => e.PriceItems)
                  .WithOne(e => e.PriceList)
                  .HasForeignKey(e => e.PriceListId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Cấu hình bảng PriceItem
        modelBuilder.Entity<PriceItem>(entity =>
        {
            entity.ToTable("PriceItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ServiceCode).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
        });

        // Seed Data theo đúng yêu cầu tuần 05 (Mục 3.2 - Bước 5)
        // Ít nhất 2 Customer, 1 Contract ở trạng thái Draft và 1 PriceList có 2 PriceItem.
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Công ty Minh Phát", Status = "Active" },
            new Customer { Id = 2, Name = "Công ty TNHH Hoàng Long", Status = "Active" }
        );

        modelBuilder.Entity<Contract>().HasData(
            new Contract
            {
                Id = 1,
                ContractNo = "HD-2026-018",
                CustomerId = 1,
                StartDate = DateTime.SpecifyKind(new DateTime(2026, 1, 1), DateTimeKind.Utc),
                EndDate = DateTime.SpecifyKind(new DateTime(2026, 12, 31), DateTimeKind.Utc),
                Status = "Draft",
                Description = "Hợp đồng dịch vụ bảo trì CNTT 2026",
                AttachmentUrl = null, // Chưa có file đính kèm -> để test luồng lỗi CTR-02
                TotalAmount = 50000000m
            }
        );

        modelBuilder.Entity<PriceList>().HasData(
            new PriceList
            {
                Id = 1,
                Name = "Bảng giá tiêu chuẩn 2026",
                EffectiveDate = DateTime.SpecifyKind(new DateTime(2026, 1, 1), DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<PriceItem>().HasData(
            new PriceItem
            {
                Id = 1,
                PriceListId = 1,
                ServiceCode = "SRV-IT-SUPPORT",
                UnitPrice = 5000000m
            },
            new PriceItem
            {
                Id = 2,
                PriceListId = 1,
                ServiceCode = "SRV-CLOUD-BACKUP",
                UnitPrice = 3500000m
            }
        );
    }
}
