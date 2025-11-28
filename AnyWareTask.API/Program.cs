
using AnyWareTask.API.Extention;
using AnyWareTask.API.Helpers;
using AnyWareTask.Domain.OrderDbContext;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Serilog;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

});
Log.Logger = new LoggerConfiguration()
 .WriteTo.Console()
 .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
 .CreateLogger();

builder.Host.UseSerilog();
builder.Services.AddSingleton<IConnectionMultiplexer>(conf =>
{
    var redisConfiguration = builder.Configuration.GetConnectionString("redis");

    try
    {
        
        var configOptions = ConfigurationOptions.Parse(redisConfiguration);
        configOptions.AbortOnConnectFail = false; 

        var connection = ConnectionMultiplexer.Connect(configOptions);
        connection.ConnectionFailed += (_, e) =>
        {
            Console.WriteLine($"Redis Connection Failed: {e.Exception?.Message}");
        };
        return connection;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Could not connect to Redis: {ex.Message}");
        return null!;
    }
    
});
builder.Services.AddAplicationServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
