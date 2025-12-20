using HomeFinish.Application.Common.Services;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Infrastructure.Repositories;

namespace HomeFinish.Presentation.ServiceCollectionExtentions
{
    public static class InfrastructureServiceCollectionExtentions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IPackageItemRepository, PackageItemRepository>();
            services.AddScoped<IPackageRepository, PackageRepository>();
            services.AddScoped<IStoreProductRepository, StoreProductRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICartItemRepository, CartItemsRepository>();
            services.AddScoped<IStoreRepository, StoreRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOrderRepo, OrderRepo>();
            services.AddScoped<IOrderItemRepo, OrderItemRepo>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<IStoreLocationRepo, StoreLocationRepo>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductImageRepository, ProductImageRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();
  
            return services;

        }

    }
}
