using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

public readonly record struct StationRunResult(bool Success, Time Time, FailReason Reason = FailReason.None) : ISimulationResult
{
    public static ISimulationResult Ok(Time time)
    {
        return new StationRunResult(true, time, FailReason.None);
    }

    public static ISimulationResult Fail(Time time, FailReason reason)
    {
        return new StationRunResult(false, time, reason);
    }

    public static readonly ISimulationResult OkZero = new StationRunResult(true, Time.Zero(), FailReason.None);
}