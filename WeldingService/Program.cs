using Npgsql;
using Microsoft.EntityFrameworkCore;
using WeldingService.Data;
using WeldingService.Repositories;
using WeldingService.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Welding");
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("Задайте ConnectionStrings:Welding.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connection));
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IPortfolioLookup, PortfolioLookup>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false));
    options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
});

var app = builder.Build();
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (Exception ex) when (!context.Response.HasStarted
        && ex is not OperationCanceledException)
    {
        var (code, detail) = ex switch
        {
            OrderNotFoundException => (404, ex.Message),
            BusinessRuleException => (400, ex.Message),
            DbUpdateConcurrencyException => (409, "Запись уже изменена."),
            DbUpdateException { InnerException: PostgresException pg }
                when pg.SqlState.StartsWith("23") =>
                    (409, "Нарушено ограничение базы данных."),
            _ => (500, "Ошибка при обработке запроса.")
        };

        if (code == 500)
            app.Logger.LogError(ex, "Ошибка API {Path}", context.Request.Path);

        context.Response.Clear();
        await Results.Problem(detail: detail, statusCode: code)
            .ExecuteAsync(context);
    }
});
app.MapControllers();
app.MapGet("/", () => "WeldingService API | GET /api/orders");
app.Run();