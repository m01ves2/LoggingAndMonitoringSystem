using Microsoft.EntityFrameworkCore;
using SpacecraftMaintenanceStation.API.Loggers;
using SpacecraftMaintenanceStation.Application;
using SpacecraftMaintenanceStation.Infrastructure;
using SpacecraftMaintenanceStation.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);


builder.Logging.ClearProviders(); //Удаляет ранее зарегистрированные ILoggerProvider

//AddConsole() и AddJsonConsole() не являются двумя независимыми провайдерами. Они используют одну реализацию ConsoleLoggerProvider, но AddJsonConsole() дополнительно выбирает JSON-форматтер.
builder.Logging.AddJsonConsole(); //Это настройка формата(JSON) представления события при выводе в консоль.Подключает консольный провайдер с JSON-форматтером
//builder.Logging.AddConsole(); //обычный кресротеый провайдер с текстовым форматтером

builder.Logging.AddDebug(); //Подключает вывод в Debug Output

builder.Logging.AddEventSourceLogger(); //Подключает вывод событий для диагностических инструментов

builder.Logging.AddProvider(new FileLoggerProvider("log.txt")); // наш файловый провайдер, который мы сами должны тут реализовать. и мы его реализовали!

//builder.Logging.AddProvider(new PostgreSqlLoggerProvider()); //наш postgresql провайдер, который мы тоже должны сами реализовать. ведь стандартный ILogger его не имеет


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

var factory = app.Services.GetRequiredService<ILoggerFactory>();
var logger = factory.CreateLogger("MyExperiment");
logger.LogInformation("Hello from LoggerFactory!");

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
