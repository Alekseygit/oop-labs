using Lab5.Application.Abstractions.Repositories;

namespace Lab5.Application.Abstractions;

public interface IPersistenceContext
{
    IBankAccountsRepository Accounts { get; }

    IHistoryRepository Histories { get; }

    ISessionRepository Sessions { get; }
}