using HomeFinish.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.DataAccess
{
    public class HomeFinishDbContext : IdentityDbContext<User>
    {
        public HomeFinishDbContext(DbContextOptions<HomeFinishDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<Store> Stores => Set<Store>();
        public DbSet<StoreLocation> StoreLocations => Set<StoreLocation>();
        public DbSet<StoreProduct> StoreProducts => Set<StoreProduct>();
        public DbSet<StoreProductImage> StoreProductImages => Set<StoreProductImage>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<PackageItem> PackageItems => Set<PackageItem>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<User> Users => Set<User>();
        public DbSet<ResetPasswordCode> ResetPasswordCodes => Set<ResetPasswordCode>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // --- Decimal precision ---
            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Entity<Product>()
                .Property(p => p.Discount)
                .HasColumnType("decimal(18,2)")
                .IsRequired(false);

            builder.Entity<Order>()
                .Property(o => o.TotalPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Entity<Package>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Entity<StoreProduct>()
                .Property(sp => sp.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Entity<SubCategory>()
                .Property(sc => sc.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // --- Relationships ---

            // CartItem → Product
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cart → CartItems
            builder.Entity<Cart>()
                .HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // OrderItem → Product
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order → OrderItems
            builder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);

            // StoreProduct → Category
            builder.Entity<StoreProduct>()
                .HasOne(sp => sp.Category)
                .WithMany()
                .HasForeignKey(sp => sp.CategoryId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(false);

            // StoreProduct → SubCategory
            builder.Entity<StoreProduct>()
                .HasOne(sp => sp.SubCategory)
                .WithMany()
                .HasForeignKey(sp => sp.SubCategoryId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired(false);

            // StoreProduct → Store
           /* builder.Entity<StoreProduct>()
                .HasOne(sp => sp.Store)
                .WithMany(s => s.StoreProducts)
                .HasForeignKey(sp => sp.StoreId)
                .OnDelete(DeleteBehavior.Restrict);*/

            // StoreProduct → Product
            builder.Entity<StoreProduct>()
                .HasOne(sp => sp.Product)
                .WithMany(p => p.StoreProducts)
                .HasForeignKey(sp => sp.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // StoreProductImage → StoreProduct
            builder.Entity<StoreProductImage>()
                .HasOne(spi => spi.StoreProduct)
                .WithMany(sp => sp.StoreProductImages)
                .HasForeignKey(spi => spi.StoreProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Review → Product
            builder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Review → User
            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

           /* builder.Entity<Review>()
                .HasOne(r => r.Store)
                .WithMany(s => s.Reviews)
                .HasForeignKey(r => r.StoreId)
                .OnDelete(DeleteBehavior.Cascade);*/


            // Product default quantity
            builder.Entity<Product>()
                .Property(p => p.Quantity)
                .HasDefaultValue(1);

            // Apply configurations from assembly
            builder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);

            // Seed data if needed
            SeedData(builder);

            base.OnModelCreating(builder);
        }

        private static void SeedData(ModelBuilder builder)
        {
            // Add initial seed data here if needed
        }
    }
}
