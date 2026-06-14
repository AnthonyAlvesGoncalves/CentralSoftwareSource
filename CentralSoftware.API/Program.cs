using CentralSoftware.Application.Contract;
using CentralSoftware.Application.Services;
using CentralSoftware.Infrastructure.Contratos;
using CentralSoftware.Infrastructure;
using CentralSoftware.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Use InMemory for a lightweight local example.
// For production swap to UseSqlServer or UseNpgsql and run Migrations.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<SoftwareDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ISoftwareRepository, SoftwareRepository>();
builder.Services.AddScoped<ISoftwareService, SoftwareService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<SoftwareDbContext>();
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        // Logar erros
    }
}
app.MapControllers();

app.Run();