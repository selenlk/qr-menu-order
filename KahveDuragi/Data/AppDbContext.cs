using KahveDuragi.Models;
using Microsoft.EntityFrameworkCore;

namespace KahveDuragi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CafeTable> CafeTables => Set<CafeTable>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Her masanın QR kodu tekil olmalı
        modelBuilder.Entity<CafeTable>()
            .HasIndex(t => t.Code)
            .IsUnique();

        // Kategorisinde ürün varsa kategori silinemez
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Sipariş silinince satırları da silinir
        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Ürün menüden silinse bile sipariş satırı kalır (ad/fiyat kopyalandığı için okunabilir)
        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.CafeTable)
            .WithMany(t => t.Orders)
            .HasForeignKey(o => o.CafeTableId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
