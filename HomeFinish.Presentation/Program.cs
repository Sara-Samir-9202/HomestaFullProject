using HomeFinish.Application.Mapper;
using HomeFinish.Application.ProductImage.Commands.Handlers;
using HomeFinish.Application.Review;
using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
//using HomeFinish.Core.Autompper;
using System;

namespace HomeFinish.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =======================
            // Connection String & DbContext
            // =======================
            var connectionString = builder.Configuration.GetConnectionString("HomeFinishConnection")
                ?? throw new InvalidOperationException("Connection string 'HomeFinishConnection' not found.");

            builder.Services.AddDbContext<HomeFinishDbContext>(options =>
                options.UseSqlServer(connectionString));

            // =======================
            // Identity
            // =======================
            builder.Services.AddIdentity<User, IdentityRole>()
                .AddEntityFrameworkStores<HomeFinishDbContext>()
                .AddDefaultTokenProviders();

            // =======================
            // Repositories
            // MediatR
            // =======================
            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(HomeFinish.Application.User.Commands.CreateUserCommand).Assembly));

            /// Repositories
            // =======================
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IStoreRepository, StoreRepository>();  // << مهم
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IOrderRepo, OrderRepo>();
            builder.Services.AddScoped<IOrderItemRepo, OrderItemRepo>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            builder.Services.AddScoped<IStoreLocationRepo, StoreLocationRepo>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
     
            builder.Services.AddScoped<IStoreProductRepository, StoreProductRepository>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();


            //using MediatR for ProductImageCommandHandler
            builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ProductImageCommandHandler).Assembly));
            // =======================
            // AutoMapper
            // =======================
            builder.Services.AddAutoMapper(x => x.AddProfile(new DomainProfile()));

            // =======================
            // MediatR
            // =======================
            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(HomeFinish.Application.User.Commands.CreateUserCommand).Assembly));

            // =======================
            // Controllers & JSON options
            // =======================
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
                });

            // =======================
            // Swagger
            // =======================
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // =======================
            // Build the App -             !
            // =======================
            var app = builder.Build();

            // =======================
            // Test Services (                  )
            // =======================
            try
            {
                using var scope = app.Services.CreateScope();
                var services = scope.ServiceProvider;
                Console.WriteLine("? Testing services...");
            }
            catch (Exception ex)
            {
                Console.WriteLine("???            :");
                Console.WriteLine(ex.Message);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("        :");
                    Console.WriteLine(ex.InnerException.Message);
                }
                throw;
            }

            // =======================
            // HTTP Request Pipeline
            // =======================
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            //for image serving
            app.UseStaticFiles();
            app.MapControllers();

            app.Run();
        }
    }
}