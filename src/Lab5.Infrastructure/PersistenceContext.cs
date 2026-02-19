using Lab5.Application.Abstractions;
using Lab5.Application.Abstractions.Repositories;

namespace Lab5.Infrastructure;

public sealed class PersistenceContext : IPersistenceContext
{
    public PersistenceContext(
        IBankAccountsRepository accounts,
        IHistoryRepository histories,
        ISessionRepository sessions)
    {
        Accounts = accounts;
        Histories = histories;
        Sessions = sessions;
    }

    public IBankAccountsRepository Accounts { get; }

    public IHistoryRepository Histories { get; }

    public ISessionRepository Sessions { get; }
}