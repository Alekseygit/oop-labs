using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

public readonly record struct RouteRunResult(bool Success, Time Time, FailReason Reason = FailReason.None) : ISimulationResult
{
    public static ISimulationResult Ok(Time time)
    {
        return new RouteRunResult(true, time, FailReason.None);
    }

    public static ISimulationResult Fail(Time time, FailReason reason)
    {
        return new RouteRunResult(false, time, reason);
    }

    public static readonly ISimulationResult OkZero = new RouteRunResult(true, Time.Zero(), FailReason.None);
}