using Microsoft.EntityFrameworkCore;

namespace Northwind.Services.EntityFramework.Entities;

public class NorthwindContext : DbContext
{
    public NorthwindContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Employee> Employees { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderDetail> OrderDetails { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Shipper> Shippers { get; set; }

    public DbSet<Supplier> Suppliers { get; set; }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0058:Expression value is never used", Justification = "Silenced")]
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder
            .Entity<Category>()
            .HasKey(k => k.CategoryId);

        modelBuilder
            .Entity<Supplier>()
            .HasKey(k => k.SupplierId);

        modelBuilder
            .Entity<Customer>()
            .HasKey(k => k.CustomerId);

        modelBuilder
            .Entity<Shipper>()
            .HasKey(k => k.ShipperId);

        modelBuilder
            .Entity<Employee>(entity =>
            {
                entity.HasKey(k => k.EmployeeId);

                entity.HasOne(o => o.Manager)
                    .WithMany(m => m.Subordinates)
                    .HasForeignKey(p => p.ReportsTo)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        modelBuilder
            .Entity<Product>(entity =>
            {
                entity.HasKey(k => k.ProductId);

                entity.HasOne(o => o.Supplier)
                      .WithMany()
                      .HasForeignKey(p => p.SupplierId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(o => o.Category)
                      .WithMany()
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

        modelBuilder
            .Entity<Order>(entity =>
            {
                entity.HasKey(k => k.OrderId);

                entity.HasOne(o => o.Employee)
                      .WithMany()
                      .HasForeignKey(p => p.EmployeeId);

                entity.HasOne(o => o.Customer)
                      .WithMany()
                      .HasForeignKey(p => p.CustomerId);

                entity.HasOne(o => o.Shipper)
                      .WithMany()
                      .HasForeignKey(p => p.ShipVia);
            });

        modelBuilder
            .Entity<OrderDetail>(entity =>
            {
                entity.HasKey(k => new { k.OrderId, k.ProductId });
                entity.Property(p => p.OrderId).IsRequired();
                entity.Property(p => p.ProductId).IsRequired();
                entity.Property(p => p.UnitPrice).IsRequired();
                entity.Property(p => p.Quantity).IsRequired();
                entity.Property(p => p.Discount).IsRequired();

                entity.HasOne(od => od.Order)
                      .WithMany(o => o.OrderDetails)
                      .HasForeignKey(od => od.OrderId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(od => od.Product)
                      .WithMany(p => p.OrderDetails)
                      .HasForeignKey(od => od.ProductId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
    }
}
