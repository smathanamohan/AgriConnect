using Scalar.AspNetCore;
using FarmerService.Data;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Shared.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FarmerDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("FarmerDbConnection")));

// Same JWT settings as every other service: the token is issued by the Admin service
builder.Services.AddAgriConnectJwt(builder.Configuration);

// OpenAPI document + Scalar UI at /scalar/v1
builder.Services.AddOpenApi();

builder.Services.AddControllers();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
