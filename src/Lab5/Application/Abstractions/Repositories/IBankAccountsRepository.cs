using Lab5.Domain;

namespace Lab5.Application.Abstractions.Repositories;

public interface IBankAccountsRepository
{
    void Add(BankAccount account);

    BankAccount? TryGetAccountById(Guid id);
}