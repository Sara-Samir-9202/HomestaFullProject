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

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<Store> Stores => Set<Store>();
        public DbSet<StoreLocation> StoreLocations => Set<StoreLocation>();
        public DbSet<StoreProduct> StoreProducts => Set<StoreProduct>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItem => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<PackageItem> PackageItems => Set<PackageItem>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<User> Users => Set<User>();
        public DbSet<ResetPasswordCode> ResetPasswordCodes => Set<ResetPasswordCode>();


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
            SeedData(builder);
        }

        private static void SeedData(ModelBuilder builder)
        {
           

        }

    }
}
