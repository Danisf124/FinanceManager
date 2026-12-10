using System.Text.Json.Serialization;
using FinanceManager.Data;
using FinanceManager.Models;
using FinanceManager.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<ICategoryService, CategoryService>();
builder.Services.AddSingleton<IInvoiceService, InvoiceService>();
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<IInvoiceRepository, InMemoryInvoiceRepository>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapControllers();


app.Run();
