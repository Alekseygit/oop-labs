using Lab5.Application.Abstractions.Repositories;
using Lab5.Domain;

namespace Lab5.Infrastructure.Infrastructure.Repositories;

public class BankAccountRepository : IBankAccountsRepository
{
    private readonly Dictionary<Guid, BankAccount> _values = [];

    public void Add(BankAccount account)
    {
        _values.Add(account.Id, account);
    }

    public BankAccount? TryGetAccountById(Guid id)
    {
        return _values[id];
    }
}