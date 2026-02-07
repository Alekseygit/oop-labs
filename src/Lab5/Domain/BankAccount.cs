using Lab5.Domain.Operations;
using System.Collections.ObjectModel;

namespace Lab5.Domain;

public class BankAccount
{
    public Guid Id { get; }

    public int Balance { get; private set; }

    public string Pin { get; }

    public Collection<IOperation> History { get; }

    public BankAccount(string pin)
    {
        Id = Guid.NewGuid();
        Balance = 0;
        History = [];
        Pin = pin;
    }

    public OperationResult Accept(IOperation operation)
    {
        History.Add(operation);
        return operation.Visit(this);
    }

    public void SetBalance(int balance)
    {
        Balance = balance;
    }
}