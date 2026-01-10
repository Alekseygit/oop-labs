namespace Itmo.ObjectOrientedProgramming.Lab3.BattleParameters;

public abstract record BattleResult
{
    private BattleResult() { }

    public sealed record WinFirstPlayer : BattleResult;

    public sealed record WinSecondPlayer : BattleResult;

    public sealed record Draw : BattleResult;
}