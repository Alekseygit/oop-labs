using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public readonly record struct SimulationResult(bool Success, Time Time, FailReason Reason = FailReason.None)
{
    public static SimulationResult Ok(Time time)
    {
        return new SimulationResult(true, time, FailReason.None);
    }

    public static SimulationResult Fail(Time time, FailReason reason)
    {
        return new SimulationResult(false, time, reason);
    }

    public static readonly SimulationResult OkZero = new(true, Time.Zero(), FailReason.None);
}