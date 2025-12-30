using HomeFinish.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace HomeFinish.DataAccess
{
    public class HomeFinishDbContext : IdentityDbContext<User>
    {
        public HomeFinishDbContext(DbContextOptions<HomeFinishDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ColorProduct> ColorProduct => Set<ColorProduct>();
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<Store> Stores => Set<Store>();
        public DbSet<StoreLocation> StoreLocations => Set<StoreLocation>();
        //public DbSet<StoreProduct> StoreProducts => Set<StoreProduct>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<PackageItem> PackageItems => Set<PackageItem>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<User> Users => Set<User>();
        public DbSet<ResetPasswordCode> ResetPasswordCodes => Set<ResetPasswordCode>();


        //public DbSet<StoreProductImage> StoreProductImages => Set<StoreProductImage>();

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

            builder.Entity<Product>()
    .HasOne(p => p.Store)
    .WithMany(s => s.Product)  // make sure you add a Products collection in Store
    .HasForeignKey(p => p.StoreId)
    .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Product>()
      .HasOne(p => p.Category)
      .WithMany()
      .HasForeignKey(p => p.CategoryId)
      .OnDelete(DeleteBehavior.Restrict);



            builder.Entity<Product>()
                .HasOne(p => p.SubCategory)
                .WithMany(sc => sc.Products) // add Products collection in SubCategory
                .HasForeignKey(p => p.SubCategoryId)
                .OnDelete(DeleteBehavior.Cascade);



            //builder.Entity<StoreProduct>()
            //    .HasOne(sp => sp.Category)
            //    .WithMany()
            //    .HasForeignKey(sp => sp.CategoryId)
            //    .OnDelete(DeleteBehavior.NoAction)
            //    .IsRequired(false);  


            //builder.Entity<StoreProduct>()
            //    .HasOne(sp => sp.SubCategory)
            //    .WithMany()
            //    .HasForeignKey(sp => sp.SubCategoryId)
            //    .OnDelete(DeleteBehavior.NoAction)
            //    .IsRequired(false);  


            //builder.Entity<StoreProduct>()
            //    .HasOne(sp => sp.Store)
            //    .WithMany(s => s.StoreProducts)
            //    .HasForeignKey(sp => sp.StoreId)
            //    .OnDelete(DeleteBehavior.Restrict);


            //builder.Entity<StoreProduct>()
            //    .HasOne(sp => sp.Product)
            //    .WithMany(p => p.StoreProducts)
            //    .HasForeignKey(sp => sp.ProductId)
            //    .OnDelete(DeleteBehavior.Restrict);


            //builder.Entity<StoreProductImage>()
            //    .HasOne(spi => spi.StoreProduct)
            //    .WithMany(sp => sp.StoreProductImages)
            //    .HasForeignKey(spi => spi.StoreProductId)
            //    .OnDelete(DeleteBehavior.Cascade);  


            builder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);

            // Seed data if needed
            SeedData(builder);

            base.OnModelCreating(builder);
        }

        private static void SeedData(ModelBuilder builder)
        {

        }
    }
}
