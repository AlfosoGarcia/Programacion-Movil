using Microsoft.EntityFrameworkCore;
using PurchaseOrderProcessing.Domain.Entities;

namespace PurchaseOrderProcessing.Infrastructure.Data;

/// <summary>
/// Contexto principal de Entity Framework Core.
///
/// Su función es representar la conexión entre las entidades
/// escritas en C# y las tablas almacenadas en SQL Server.
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Recibe la configuración de conexión desde Program.cs.
    /// </summary>
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Cada DbSet representa una tabla administrada por EF Core.
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    /// <summary>
    /// Configura el modelo que posteriormente Entity Framework
    /// transforma en tablas, columnas, relaciones y restricciones.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureProduct(modelBuilder);
        ConfigureOrder(modelBuilder);
        ConfigureOrderDetail(modelBuilder);
        ConfigureAuditLog(modelBuilder);

        // Inserta productos iniciales para probar el sistema.
        SeedData(modelBuilder);
    }

    /// <summary>
    /// Configuración de la tabla Products.
    /// </summary>
    private static void ConfigureProduct(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            // Define Id como clave primaria.
            entity.HasKey(p => p.Id);

            // El nombre es obligatorio y tiene un máximo de 150 caracteres.
            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            // Configuración recomendada para valores monetarios.
            entity.Property(p => p.Price)
                .HasPrecision(18, 2);

            entity.Property(p => p.Stock)
                .IsRequired();

            // Restricciones directamente a nivel de SQL Server.
            // Protegen la integridad de la información incluso si
            // alguien intenta modificar la base de datos fuera de la API.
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

    /// <summary>
    /// Configuración de la tabla Orders.
    /// </summary>
    private static void ConfigureOrder(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.Total)
                .HasPrecision(18, 2);

            // Guarda el enum como texto en la base de datos.
            // Ejemplo: Pending, Paid o Cancelled.
            entity.Property(o => o.Status)
                .HasConversion<string>()
                .HasMaxLength(30);
        });
    }

    /// <summary>
    /// Configuración de la tabla OrderDetails y sus relaciones.
    /// </summary>
    private static void ConfigureOrderDetail(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(od => od.Id);

            entity.Property(od => od.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(od => od.Subtotal)
                .HasPrecision(18, 2);

            // Una orden puede contener muchos OrderDetails.
            entity.HasOne(od => od.Order)
                .WithMany(o => o.Details)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Un producto puede aparecer en muchos OrderDetails.
            entity.HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)

                // Evita eliminar un producto que forme parte
                // del historial de una orden.
                .OnDelete(DeleteBehavior.Restrict);

            // Reglas de integridad para los detalles de la orden.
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

    /// <summary>
    /// Configuración de los registros de auditoría.
    /// </summary>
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

            // Una orden puede tener varios registros de auditoría.
            entity.HasOne(a => a.Order)
                .WithMany(o => o.AuditLogs)
                .HasForeignKey(a => a.OrderId)

                // Si una orden se elimina, el log se conserva
                // pero su OrderId pasa a NULL.
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    /// <summary>
    /// Agrega productos iniciales a la base de datos.
    ///
    /// HasData permite que los datos formen parte de las migraciones,
    /// haciendo que los diferentes integrantes tengan el mismo
    /// conjunto inicial de productos.
    /// </summary>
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