using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OMSApp.API.DAL.Entities;

namespace OMSApp.API.DAL.Data
{
    // DİQQƏT: əvvəl "IdentityDbContext" (generic olmayan) idi — bu, ApplicationUser-i
    // YOX, Identity-nin default IdentityUser-ini istifadə edirdi. Identity stores
    // (AddIdentity<ApplicationUser,...>) ilə uyğunsuzluq yaradırdı.
    // İndi "IdentityDbContext<ApplicationUser>" olaraq düzəldildi.
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // Identity cədvəlləri üçün vacibdir

            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Wireless Mouse", Price = 15.99m, StockQuantity = 100 },
                new Product { Id = 2, Name = "Mechanical Keyboard", Price = 49.99m, StockQuantity = 50 },
                new Product { Id = 3, Name = "USB-C Hub", Price = 24.50m, StockQuantity = 75 }
            );
        }
    }
}
