namespace Lab5.Domain.Operations;

public interface IOperation
{
    public OperationResult Visit(BankAccount bankAccount);
}