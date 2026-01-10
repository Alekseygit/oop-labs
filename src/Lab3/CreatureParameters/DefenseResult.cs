namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

public abstract record DefenseResult
{
    private DefenseResult() { }

    public sealed record AlreadyDead : DefenseResult;

    public sealed record Killed : DefenseResult;

    public sealed record Alive : DefenseResult;
}