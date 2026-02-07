using Lab5.Application.Abstractions.Repositories;
using Lab5.Domain.Operations;
using Lab5.Infrastructure.Infrastructure.Repositories;

namespace Lab5.Domain.Services;

public class AccountService
{
    private readonly IBankAccountsRepository _repository;

    public AccountService()
    {
        _repository = new BankAccountRepository();
    }

    public AccountService(IBankAccountsRepository repository)
    {
        _repository = repository;
    }

    public Guid CreateAccount(Guid adminSessionKey, string pin)
    {
        var account = new BankAccount(pin);
        _repository.Add(account);
        return account.Id;
    }

    public int GetBalance(Guid accountId)
    {
        BankAccount? account = _repository.TryGetAccountById(accountId);
        return account?.Balance ?? throw new ArgumentException($"Account with ID {accountId} not found");
    }

    public OperationResult Withdraw(Guid accountId, int amount)
    {
        IOperation operation = new Withdraw(amount);
        BankAccount? account = _repository.TryGetAccountById(accountId);
        return account == null ? throw new ArgumentException($"Account with ID {accountId} not found") : account.Accept(operation);
    }

    public OperationResult Deposit(Guid accountId, int amount)
    {
        IOperation operation = new Deposit(amount);
        BankAccount? account = _repository.TryGetAccountById(accountId);
        return account == null ? throw new ArgumentException($"Account with ID {accountId} not found") : account.Accept(operation);
    }

    public IReadOnlyCollection<IOperation> GetHistory(Guid accountId)
    {
        BankAccount? account = _repository.TryGetAccountById(accountId);
        return account == null ? throw new ArgumentException($"Account with ID {accountId} not found") : account.History;
    }
}