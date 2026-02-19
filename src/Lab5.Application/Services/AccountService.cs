using Lab5.Application.Abstractions;
using Lab5.Application.Contracts.Services;
using Lab5.Domain;
using Lab5.Domain.Operations;

namespace Lab5.Application.Services;

public class AccountService : IAccountService
{
    private readonly IPersistenceContext _context;

    public AccountService(IPersistenceContext context)
    {
        _context = context;
    }

    public Guid CreateAccount(Guid adminSessionKey, string pin)
    {
        var account = new BankAccount(pin);
        _context.Accounts.Add(account);
        return account.Id;
    }

    public BankAccount GetAccount(Guid accountId)
    {
        BankAccount? account = _context.Accounts.TryGetAccountById(accountId);
        return account ?? throw new ArgumentException($"Account with ID {accountId} not found");
    }

    public int GetBalance(Guid accountId)
    {
        BankAccount? account = _context.Accounts.TryGetAccountById(accountId);
        return account?.Balance ?? throw new ArgumentException($"Account with ID {accountId} not found");
    }

    public OperationResult Withdraw(Guid accountId, int amount)
    {
        IOperation operation = new Withdraw(amount);
        BankAccount? account = _context.Accounts.TryGetAccountById(accountId);
        if (account == null)
            throw new ArgumentException($"Account with ID {accountId} not found");
        _context.Histories.Add(account.Id, operation);
        return account.Accept(operation);
    }

    public OperationResult Deposit(Guid accountId, int amount)
    {
        IOperation operation = new Deposit(amount);
        BankAccount? account = _context.Accounts.TryGetAccountById(accountId);
        if (account == null)
        {
            throw new ArgumentException($"Account with ID {accountId} not found");
        }

        _context.Histories.Add(account.Id, operation);
        return account.Accept(operation);
    }

    public ICollection<IOperation> GetHistory(Guid accountId)
    {
        BankAccount? account = _context.Accounts.TryGetAccountById(accountId);
        return account == null ? throw new ArgumentException($"Account with ID {accountId} not found") : _context.Histories.TryGetHistoryById(accountId);
    }
}