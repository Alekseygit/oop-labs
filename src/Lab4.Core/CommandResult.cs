namespace Itmo.ObjectOrientedProgramming.Lab4.Core;

public abstract record CommandResult
{
    public sealed record Success() : CommandResult;

    public sealed record Fail(string Reason) : CommandResult;
}