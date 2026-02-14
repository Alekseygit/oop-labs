using Lab5.Application.Abstractions.Repositories;
using Lab5.Domain;
using Lab5.Domain.Operations;

namespace Lab5.Application.Services;

public class AccountService
{
    private readonly IBankAccountsRepository _bankRepository;

    private readonly IHistoryRepository _historyRepository;

    public AccountService(IBankAccountsRepository bankRepository, IHistoryRepository historyRepository)
    {
        _bankRepository = bankRepository;
        _historyRepository = historyRepository;
    }

    public Guid CreateAccount(Guid adminSessionKey, string pin)
    {
        var account = new BankAccount(pin);
        _bankRepository.Add(account);
        return account.Id;
    }

    public int GetBalance(Guid accountId)
    {
        BankAccount? account = _bankRepository.TryGetAccountById(accountId);
        return account?.Balance ?? throw new ArgumentException($"Account with ID {accountId} not found");
    }

    public OperationResult Withdraw(Guid accountId, int amount)
    {
        IOperation operation = new Withdraw(amount);
        BankAccount? account = _bankRepository.TryGetAccountById(accountId);
        if (account == null)
            throw new ArgumentException($"Account with ID {accountId} not found");
        _historyRepository.Add(account.Id, operation);
        return account.Accept(operation);
    }

    public OperationResult Deposit(Guid accountId, int amount)
    {
        IOperation operation = new Deposit(amount);
        BankAccount? account = _bankRepository.TryGetAccountById(accountId);
        if (account == null)
        {
            throw new ArgumentException($"Account with ID {accountId} not found");
        }

        _historyRepository.Add(account.Id, operation);
        return account.Accept(operation);
    }

    public ICollection<IOperation> GetHistory(Guid accountId)
    {
        BankAccount? account = _bankRepository.TryGetAccountById(accountId);
        return account == null ? throw new ArgumentException($"Account with ID {accountId} not found") : _historyRepository.TryGetHistoryById(accountId);
    }
}