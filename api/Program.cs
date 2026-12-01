using Api.Database;
using Api.Services;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PostgreSQL");

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

RegisterConfiguration(builder);
RegisterAuthentication(builder);

#if DEBUG
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
});
#endif

RegisterServices(builder);

builder.Services.AddMediatR(options =>
{
    var assembly = Assembly.GetExecutingAssembly();
    options.RegisterServicesFromAssembly(assembly);
});

builder.Services.AddDbContext<DatabaseContext>(options =>
{
    options.UseNpgsql(connectionString);
});

AddSwagger(builder);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    await context.Database.MigrateAsync();
}

_ = Task.Run(async () =>
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    await context.SetupHospitalReferenceData();
    try
    {
        var wooCommerceSyncService = scope.ServiceProvider.GetRequiredService<IWooCommerceSyncService>();
        await wooCommerceSyncService.SyncAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error during WooCommerce sync: {ex.Message}");
    }
});

UseSwagger(app);

app.UseForwardedHeaders();
app.UseHttpsRedirection();

#if DEBUG
app.UseCors("AllowAngularApp");
#endif

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");
RegisterRoutes(api);

app.Run();

public partial class Program { }