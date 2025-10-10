namespace Itmo.ObjectOrientedProgramming.Lab1;

public readonly record struct SimResult(bool Success, Time Time, FailReason Reason = FailReason.None)
{
    public static SimResult Ok(Time t) => new(true, t, FailReason.None);

    public static SimResult Fail(Time t, FailReason reason) => new(false, t, reason);

    public static readonly SimResult OkZero = new(true, Time.Zero(), FailReason.None);
}