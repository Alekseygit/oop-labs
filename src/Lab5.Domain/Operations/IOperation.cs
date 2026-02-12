namespace Lab5.Domain.Operations;

public interface IOperation
{
    OperationResult Visit(BankAccount bankAccount);
}