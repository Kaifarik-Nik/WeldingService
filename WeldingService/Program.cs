using Microsoft.EntityFrameworkCore;
using WeldingService.Data;
using WeldingService.Repositories;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Welding")
    ?? "Host=localhost;Port=5432;Database=welding_lab;Username=postgres";
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connection));
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IPortfolioLookup, PortfolioLookup>();

var app = builder.Build();
app.MapGet("/", () => "WeldingService");
app.Run();