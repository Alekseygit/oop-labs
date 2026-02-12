namespace Lab5.Domain.Operations;

public abstract record OperationResult
{
    private OperationResult() { }

    public sealed record Success() : OperationResult;

    public sealed record Fail(string Reason) : OperationResult;
}