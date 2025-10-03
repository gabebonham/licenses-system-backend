using Domain.Repositories;
using Domain.Repository;
using Domain.Services;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using PaymentManager.Services;
Env.Load();
var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();
builder.Services.AddDbContext<LicensesContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("LicensesDatabase")));
builder.Services.AddScoped<WebhookService>();
// Register services
builder.Services.AddScoped<SaleService>();
builder.Services.AddScoped<LicenseService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<UserService>();

// Register repositories
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILicenseRepository, LicenseRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();
app.MapControllers();
app.Run();
