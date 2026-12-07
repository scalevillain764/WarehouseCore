using Application.Auth;
using Application.Auth.TokenService;
using Application.Bins;
using Application.Companies;
using Application.CompanyContext;
using Application.Features;
using Application.Products;
using Application.Stocks;
using Application.WarehouseOperationItems;
using Application.WarehouseOperations;
using Application.Warehouses;
using Application.Zones;
using FluentValidation;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using SharpGrip.FluentValidation.AutoValidation;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Presentation.Middlewares;
using dotenv;
using dotenv.net;

namespace WarehouseCore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            DotEnv.Load();

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorPages();

            string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("JWT Secret not found");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidDataException("Connection string can not be empty");

            // Fluent validation
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

            // Db contexts
            builder.Services.AddDbContext<WmsDbContext>(x =>
            {
                x.UseNpgsql(connectionString);
            });

            builder.Services.AddDbContext<RegistryDbContext>(x =>
            {
                x.UseNpgsql(connectionString);
            });

            // Services
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IBinService, BinBuilder>();
            builder.Services.AddScoped<ICompanyService, CompanyService>();
            builder.Services.AddScoped<ICurrentCompanyContext, CurrentCompanyContext>();
            builder.Services.AddScoped<ICompanyAcessValidator, CompanyAcessValidator>();
            builder.Services.AddScoped<IWmsDbContextFactory, WmsDbContextFactory>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IStockService, StockService>();
            builder.Services.AddScoped<IWarehouseOperatiomItemService, WarehouseOperationItemService>();
            builder.Services.AddScoped<IWarehouseOperationService, WarehouseOperationService>();
            builder.Services.AddScoped<IWarehouseService, WarehouseService>();
            builder.Services.AddScoped<IZoneService, ZoneService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<UserLoginCreator>();

            // Auth
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters.ValidateIssuerSigningKey = true;

                    var sym_key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("SECRET_KEY")));
                    options.TokenValidationParameters.IssuerSigningKey = sym_key;

                    options.TokenValidationParameters.ValidateIssuer = false;
                    options.TokenValidationParameters.ValidateAudience = false;
                }
            );

            builder.Services.AddAuthorization();

            var app = builder.Build();
           
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseMiddleware<ExceptionMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
