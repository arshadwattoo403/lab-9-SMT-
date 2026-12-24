using Microsoft.EntityFrameworkCore;
using ProductsApp.Models;

namespace ProductsApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price).HasPrecision(18, 2);

                entity.HasData(
                    new Product
                    {
                        Id = 1,
                        Name = "Wireless Mechanical Keyboard",
                        Description = "Compact 75% mechanical keyboard with hot-swappable tactile switches and Bluetooth 5.1 connectivity.",
                        Category = "Electronics",
                        Price = 89.99m,
                        StockQuantity = 24,
                        IsAvailable = true,
                        CreatedAt = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc)
                    },
                    new Product
                    {
                        Id = 2,
                        Name = "Ergonomic Aluminum Laptop Stand",
                        Description = "Adjustable riser stand built from anodized aluminum for improved posture and airflow.",
                        Category = "Accessories",
                        Price = 34.50m,
                        StockQuantity = 40,
                        IsAvailable = true,
                        CreatedAt = new DateTime(2026, 12, 5, 11, 30, 0, DateTimeKind.Utc)
                    },
                    new Product
                    {
                        Id = 3,
                        Name = "USB-C 7-in-1 Multiport Hub",
                        Description = "Includes 4K HDMI, 100W Power Delivery, SD/microSD card readers, and three USB 3.0 ports.",
                        Category = "Electronics",
                        Price = 49.99m,
                        StockQuantity = 15,
                        IsAvailable = true,
                        CreatedAt = new DateTime(2026, 12, 10, 14, 15, 0, DateTimeKind.Utc)
                    },
                    new Product
                    {
                        Id = 4,
                        Name = "Noise-Canceling Studio Headphones",
                        Description = "Over-ear wireless headphones with active noise cancellation and 40-hour battery life.",
                        Category = "Audio",
                        Price = 159.00m,
                        StockQuantity = 0,
                        IsAvailable = false,
                        CreatedAt = new DateTime(2026, 12, 15, 16, 45, 0, DateTimeKind.Utc)
                    }
                );
            });
        }
    }
}
