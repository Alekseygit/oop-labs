using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

public abstract record RouteSegmentRunResult
{
    private RouteSegmentRunResult() { }

    public sealed record Success(Time Time) : RouteSegmentRunResult;

    public sealed record Fail(Time Time, FailReason Reason) : RouteSegmentRunResult;
}