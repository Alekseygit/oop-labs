using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

public abstract record RouteRunResult
{
    private RouteRunResult() { }

    public sealed record Success(Time Time) : RouteRunResult;

    public sealed record Fail(Time Time, FailReason Reason) : RouteRunResult;
}