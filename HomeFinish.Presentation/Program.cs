using HomeFinish.Application.Cart.Handlers;
using HomeFinish.Application.Common.Services;
using HomeFinish.Application.ProductImage.Commands.Handlers;
using HomeFinish.DataAccess;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Infrastructure.Repositories;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
namespace HomeFinish.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

// =======================
// DbContext
// =======================
var connectionString = builder.Configuration.GetConnectionString("HomeFinishConnection")
    ?? throw new InvalidOperationException("Connection string not found");

builder.Services.AddDbContext<HomeFinishDbContext>(options =>
    options.UseSqlServer(connectionString));

// =======================
// JWT Authentication
// =======================
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key not found");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();

// =======================
// Repositories
// =======================
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartItemRepository, CartItemsRepository>();
builder.Services.AddScoped<IStoreRepository, StoreRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepo, OrderRepo>();
builder.Services.AddScoped<IOrderItemRepo, OrderItemRepo>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IStoreLocationRepo, StoreLocationRepo>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();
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

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// =======================
// MediatR
// =======================
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(AddToCartHandler).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(ProductImageCommandHandler).Assembly);
});

// =======================
// AutoMapper
// =======================
builder.Services.AddAutoMapper(typeof(HomeFinish.Application.Mapper.DomainProfile));

// =======================
// Controllers
// =======================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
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
// Build App
// =======================
var app = builder.Build();
            // =======================
            // Build the App -             !
            // =======================
            var app = builder.Build();

// =======================
// Middleware
// =======================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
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
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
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