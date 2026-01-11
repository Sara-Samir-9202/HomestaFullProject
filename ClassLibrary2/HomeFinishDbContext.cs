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
        public DbSet<ColorProduct> ColorProduct => Set<ColorProduct>();
        public DbSet<SubCategory> SubCategories => Set<SubCategory>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<Store> Stores => Set<Store>();
        public DbSet<StoreLocation> StoreLocations => Set<StoreLocation>();
        //public DbSet<StoreProduct> StoreProducts => Set<StoreProduct>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItem => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<PackageItem> PackageItems => Set<PackageItem>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<User> Users => Set<User>();
        public DbSet<ResetPasswordCode> ResetPasswordCodes => Set<ResetPasswordCode>();


        //public DbSet<StoreProductImage> StoreProductImages => Set<StoreProductImage>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.Store)
                .WithMany(s => s.Reviews)
                .HasForeignKey(r => r.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            // CartItem → Product
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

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
            // for not allowing storing more than one order in database
            builder.Entity<Order>()
            .HasIndex(o => new { o.UserId, o.Status })
            .IsUnique()
            .HasFilter("[Status] = 0"); // Pending

            base.OnModelCreating(builder);

            builder.Entity<Product>()
            .HasOne(p => p.Store)
            .WithMany(s => s.Products)  // make sure you add a Products collection in Store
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


            builder.Entity<CartItem>()
            .HasOne(ci => ci.Color)
            .WithMany() // لو ColorProduct معندهاش Collection
            .HasForeignKey(ci => ci.ColorId)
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

            SeedData(builder);
        }

        private static void SeedData(ModelBuilder builder)
        {

        }
    }
}