using Microsoft.EntityFrameworkCore;
using SpacecraftMaintenanceStation.Application;
using SpacecraftMaintenanceStation.Infrastructure;
using SpacecraftMaintenanceStation.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("https://localhost:7273")
                                .WithHeaders("Content-Type")
                                .WithMethods("GET", "POST", "PUT"); ;
                      });
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Spacecraft Maintenance Station API v1");
    });
}

using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<StationDbContext>();
    await db.Database.MigrateAsync();

    await DbInitializer.InitializeAsync(db);
    if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("DemoData:ResetOnStartup")) {
        await DbInitializer.ResetDemoRequestsAsync(db);
    }
}

app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

app.Run();
