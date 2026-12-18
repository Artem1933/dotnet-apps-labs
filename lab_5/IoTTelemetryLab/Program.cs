using IoTTelemetryLab.Data;
using IoTTelemetryLab.Middleware;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var csb = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Не знайдено ConnectionStrings:Default в appsettings.json"));
csb.DataSource = Path.Combine(AppContext.BaseDirectory, csb.DataSource);

builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlite(csb.ConnectionString)
    .LogTo(SqlCommandCounter.OnLog,
           new[] { DbLoggerCategory.Database.Command.Name },
           LogLevel.Information));

builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();
builder.Services.Configure<TelemetrySettings>(builder.Configuration.GetSection("Telemetry"));
builder.Services.AddControllers();

var app = builder.Build();
await DbInitializer.InitializeAsync(app.Services);
app.UseMiddleware<RequestTimingMiddleware>();

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/ping")
    {
        await context.Response.WriteAsync("pong");
        return;
    }

    await next(context);
});

app.MapControllers();

app.Run();
