using Lab5.Domain.Operations;

namespace Lab5.Domain;

public class BankAccount
{
    public Guid Id { get; }

    public int Balance { get; private set; }

    public string Pin { get; }

    public BankAccount(string pin)
    {
        Id = Guid.NewGuid();
        Balance = 0;
        Pin = pin;
    }

    public OperationResult Accept(IOperation operation)
    {
        return operation.Visit(this);
    }

    public void SetBalance(int balance)
    {
        Balance = balance;
    }
}