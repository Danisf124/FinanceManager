using System.Text.Json.Serialization;
using FinanceManager.Data.RepositoryInterfaces;
using FinanceManager.Data;
using FinanceManager.Services.ServicesInterfaces;
using FinanceManager.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<ICategoryService, CategoryService>();
builder.Services.AddSingleton<IWalletService, WalletService>();
builder.Services.AddSingleton<ITransactionService, TransactionService>();
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<IWalletRepository, InMemoryWalletRepository>();
builder.Services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>();
builder.Services.AddSingleton<ITransactionRepository, InMemoryTransactionRepository>();
builder.Services.AddSingleton<IMonthlyReportRepository, InMemoryMonthlyReportRepository>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapControllers();


app.Run();
