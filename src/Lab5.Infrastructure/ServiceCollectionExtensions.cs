using Lab5.Application.Abstractions;
using Lab5.Application.Abstractions.Repositories;
using Lab5.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection collection)
    {
        collection.AddScoped<IPersistenceContext, PersistenceContext>();

        collection.AddSingleton<IBankAccountsRepository, BankAccountRepository>();
        collection.AddSingleton<IHistoryRepository, HistoryRepository>();
        collection.AddSingleton<ISessionRepository, SessionRepository>();

        return collection;
    }
}