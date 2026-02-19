using Lab5.Application;
using Lab5.Infrastructure;
using Lab5.Presentation.Http;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services
    .AddApplication()
    .AddInfrastructurePersistence()
    .AddPresentationHttp();

WebApplication app = builder.Build();
app.MapControllers();

app.Run();