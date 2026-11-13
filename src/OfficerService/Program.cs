using AgriConnect.Shared.Security;
using Microsoft.EntityFrameworkCore;
using OfficerService.Data;
using OfficerService.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<OfficerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAgriConnectJwt(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Create the database automatically and seed sample data for testing
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OfficerDbContext>();
    db.Database.Migrate();

    if (!db.Verifications.Any())
    {
        db.Verifications.AddRange(
            new Verification { RequestId = 1, QuotationId = 1, SupplierId = 3, FarmerId = 2, ItemName = "Urea Fertilizer 50kg", TotalPrice = 45000m, SupplierNotes = "Delivery in 3 days" },
            new Verification { RequestId = 2, QuotationId = 2, SupplierId = 3, FarmerId = 2, ItemName = "Paddy Seeds 20kg", TotalPrice = 18500m, SupplierNotes = "Certified seeds" });
        db.SaveChanges();
    }
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
