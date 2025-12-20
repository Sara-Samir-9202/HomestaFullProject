using HomeFinish.Application.Mapper;
using HomeFinish.Application.Review;
using HomeFinish.DataAccess;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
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
            // MediatR
            // =======================
            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(HomeFinish.Application.User.Commands.CreateUserCommand).Assembly));

            // =======================
            // Repositories
            // =======================
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IOrderRepo, OrderRepo>();
            builder.Services.AddScoped<IOrderItemRepo, OrderItemRepo>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            builder.Services.AddScoped<IStoreLocationRepo, StoreLocationRepo>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IPackageRepository,PackageRepository>();
            builder.Services.AddScoped<IPackageItemRepository,PackageItemRepository>();
            //========================
            //JWT Authentication
            //========================
            builder.Services.AddAuthentication(
                options=>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;


                }
                ).AddJwtBearer(
                options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer=true,
                        ValidateAudience=true,
                        ValidateLifetime=true,
                        ValidateIssuerSigningKey=true,

                        ValidIssuer = builder.Configuration["JWT:Issuer"],
                        ValidAudience = builder.Configuration["JWT:Audience"],
                        IssuerSigningKey= new SymmetricSecurityKey(
                            System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"])
                            )
                    };

                });


            // =======================
            // AutoMapper
            // =======================
            builder.Services.AddAutoMapper(x => x.AddProfile(new DomainProfile()));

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
            // Build the App
            // =======================
            var app = builder.Build();

            // =======================
            // WebRootPath
            // =======================
            builder.Environment.WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            // =======================
            // HTTP Request Pipeline
            // =======================
           
            
                app.UseSwagger();
            app.UseSwaggerUI(
                c => {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "HomeFinish API V1");
                    c.RoutePrefix=string.Empty;

                });
            

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
