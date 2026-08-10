using Microsoft.EntityFrameworkCore;
using PurchaseOrderProcessing.Domain.Entities;

namespace PurchaseOrderProcessing.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureProduct(modelBuilder);
        ConfigureOrder(modelBuilder);
        ConfigureOrderDetail(modelBuilder);
        ConfigureAuditLog(modelBuilder);

        SeedData(modelBuilder);
    }

    private static void ConfigureProduct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.Property(p => p.Price)
                .HasPrecision(18, 2);

            entity.Property(p => p.Stock)
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Product_Price_NonNegative",
                    "[Price] >= 0");

                t.HasCheckConstraint(
                    "CK_Product_Stock_NonNegative",
                    "[Stock] >= 0");
            });
        });
    }

    private static void ConfigureOrder(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.Total)
                .HasPrecision(18, 2);

            entity.Property(o => o.Status)
                .HasConversion<string>()
                .HasMaxLength(30);
        });
    }

    private static void ConfigureOrderDetail(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(od => od.Id);

            entity.Property(od => od.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(od => od.Subtotal)
                .HasPrecision(18, 2);

            entity.HasOne(od => od.Order)
                .WithMany(o => o.Details)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_OrderDetail_Quantity_Positive",
                    "[Quantity] > 0");

                t.HasCheckConstraint(
                    "CK_OrderDetail_UnitPrice_NonNegative",
                    "[UnitPrice] >= 0");

                t.HasCheckConstraint(
                    "CK_OrderDetail_Subtotal_NonNegative",
                    "[Subtotal] >= 0");
            });
        });
    }

    private static void ConfigureAuditLog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.Description)
                .IsRequired()
                .HasMaxLength(1000);

            entity.HasOne(a => a.Order)
                .WithMany(o => o.AuditLogs)
                .HasForeignKey(a => a.OrderId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Description = "Laptop para uso general",
                Price = 15000.00m,
                Stock = 10,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 8, 9, 0, 0, 0,
                    DateTimeKind.Utc)
            },
            new Product
            {
                Id = 2,
                Name = "Teclado Mecánico",
                Description = "Teclado mecánico USB",
                Price = 1200.00m,
                Stock = 25,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 8, 9, 0, 0, 0,
                    DateTimeKind.Utc)
            },
            new Product
            {
                Id = 3,
                Name = "Mouse",
                Description = "Mouse óptico inalámbrico",
                Price = 650.00m,
                Stock = 30,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 8, 9, 0, 0, 0,
                    DateTimeKind.Utc)
            },
            new Product
            {
                Id = 4,
                Name = "Monitor",
                Description = "Monitor Full HD 24 pulgadas",
                Price = 4200.00m,
                Stock = 12,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 8, 9, 0, 0, 0,
                    DateTimeKind.Utc)
            },
            new Product
            {
                Id = 5,
                Name = "Audífonos",
                Description = "Audífonos con micrófono",
                Price = 950.00m,
                Stock = 20,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 8, 9, 0, 0, 0,
                    DateTimeKind.Utc)
            }
        );
    }
}