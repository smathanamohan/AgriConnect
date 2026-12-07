using AdminService.Data;
using AdminService.Models;
using AdminService.Services;
using AgriConnect.Shared.Security;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AdminDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<TokenService>();
builder.Services.AddHttpClient("services", c => c.Timeout = TimeSpan.FromSeconds(5));
builder.Services.AddAgriConnectJwt(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AdminDbContext>();
    db.Database.Migrate();

    const string AdminEmail = "mathanadmin@gmail.com";
    const string AdminPassword = "mathanadmin1234";
    const string OldDefaultEmail = "admin@agriconnect.lk";

    var admin = db.Users.FirstOrDefault(u => u.Role == "Admin" && u.Email == AdminEmail)
                ?? db.Users.FirstOrDefault(u => u.Role == "Admin" && u.Email == OldDefaultEmail);

    if (admin is null)
    {
        if (!db.Users.Any(u => u.Role == "Admin"))
        {
            db.Users.Add(new User
            {
                Name = "System Admin",
                Email = AdminEmail,
                Role = "Admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword)
            });
            db.SaveChanges();
        }
    }
    else if (admin.Email == OldDefaultEmail)
    {
        // one-time switch from the old default admin to the new one
        admin.Email = AdminEmail;
        admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword);
        db.SaveChanges();
    }
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
