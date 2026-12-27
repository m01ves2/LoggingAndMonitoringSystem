using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Enrichers;
using Serilog.Events;
using SpacecraftMaintenanceStation.Application;
using SpacecraftMaintenanceStation.Infrastructure;
using SpacecraftMaintenanceStation.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

//Log.Logger = new LoggerConfiguration()
//    .MinimumLevel.Information() //для Serilog настройка уровней логгирования осуществляется именно так, а не в файле appsettings.json. Но это можно опять включить через настройку .ReadFrom.Configuration()
//    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
//    .MinimumLevel.Override("SpacecraftMaintenanceStation.API.Controllers", LogEventLevel.Information)
//    .Enrich.WithThreadId()
//    .Enrich.WithThreadName()
//    .Enrich.WithMachineName()
//    .WriteTo.Console(outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{Application}] {MachineName} ({ThreadId} {ThreadName} {Operation}) {SourceContext} {Message:lj}{NewLine}{Exception}") //пишутся все настроенные сообщения, которые настроены фильтром MinimumLevel
//                                                                                                                                                                                                                  //.WriteTo.File("log.txt") //пишутся все настроенные сообщения, которые настроены фильтром MinimumLevel
//                                                                                                                                                                                                                  //.WriteTo.File( "log.txt", restrictedToMinimumLevel: LogEventLevel.Warning) //можно еще и уровень сообщений настроить, для записи в файл
//    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7) // теперь имя файла лога содержит Day. retainedFileCountLimit отвечает исключительно за максимальное количество сохраняемых файлов, включая текущий.
//                                                                                                   // То есть Rolling Policy определяет создание новых файлов, а Retention Policy — удаление старых.
//    .Enrich.WithProperty("Application", "SpacecraftMaintenanceStation")
//    .Enrich.FromLogContext() // о добавить свойство только на время выполнения конкретной операции.
//                             // Например, при обработке заявки на обслуживание хочется, чтобы все связанные с ней сообщения содержали MaintenanceRequestId, включая сообщения из Application и Infrastructure. Использование - в коде контроллера
//    .CreateLogger(); //создаём и конфигурируем собственно логгер Serilog.

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Services.AddSerilog(); //интегрируем его в инфраструктуру логирования ASP.NET Core.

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

//var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
//Console.WriteLine(loggerFactory.GetType().FullName);

app.UseSerilogRequestLogging();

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
