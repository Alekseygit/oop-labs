namespace Lab5.Domain.Operations;

public class Deposit : IOperation
{
    public int Money { get; }

    public Deposit(int money)
    {
        Money = money;
    }

    public OperationResult Visit(BankAccount bankAccount)
    {
        bankAccount.SetBalance(bankAccount.Balance + Money);
        return new OperationResult.Success();
    }
}