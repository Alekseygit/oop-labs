using Lab5.Application.Abstractions.Repositories;
using Lab5.Infrastructure.Repositories;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddSingleton<IHistoryRepository, HistoryRepository>();
builder.Services.AddSingleton<IBankAccountsRepository, BankAccountRepository>();
builder.Services.AddSingleton<ISessionRepository, SessionRepository>();

WebApplication app = builder.Build();
app.MapControllers();

app.Run();