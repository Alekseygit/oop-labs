namespace Lab5.Domain.Operations;

public class Withdraw : IOperation
{
    public int Money { get; }

    public Withdraw(int money)
    {
        Money = money;
    }

    public OperationResult Visit(BankAccount bankAccount)
    {
        if (bankAccount.Balance < Money)
        {
            return new OperationResult.Fail("Not enough money");
        }

        bankAccount.SetBalance(bankAccount.Balance - Money);
        return new OperationResult.Success();
    }
}