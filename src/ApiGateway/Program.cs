using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5000");

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration);

builder.Services.AddCors(o => o.AddPolicy("client", p =>
    p.WithOrigins("http://localhost:5100").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors("client");
await app.UseOcelot();
app.Run();