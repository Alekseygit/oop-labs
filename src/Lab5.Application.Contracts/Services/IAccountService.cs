using Lab5.Domain;
using Lab5.Domain.Operations;

namespace Lab5.Application.Contracts.Services;

public interface IAccountService
{
    Guid CreateAccount(Guid adminSessionKey, string pin);

    BankAccount GetAccount(Guid accountId);

    int GetBalance(Guid accountId);

    OperationResult Withdraw(Guid accountId, int amount);

    OperationResult Deposit(Guid accountId, int amount);

    ICollection<IOperation> GetHistory(Guid accountId);
}