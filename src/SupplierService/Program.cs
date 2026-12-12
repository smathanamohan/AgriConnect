using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using Scalar.AspNetCore;
using AgriConnect.Shared.Security;
using SupplierService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

builder.Services.AddOpenApi();

// Database connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
builder.Services.AddAgriConnectJwt(builder.Configuration);

// Calls to the Farmer and Officer services
builder.Services.AddHttpClient<PeerServices>();

var app = builder.Build();

// Create the Supplier database and tables on first run
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();