using Itmo.ObjectOrientedProgramming.Lab1.FailReasons;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public sealed class PowerRoad : IRouteSegment
{
    private Distance Length { get; }

    private Force Force { get; }

    public PowerRoad(Distance length, Force force)
    {
        Length = length;
        Force = force;
    }

    public RouteSegmentRunResult Run(Train train)
    {
        return !train.TryApplyForce(Force) ? new RouteSegmentRunResult.Fail(Time.Zero(), new ForceTooHigh()) : train.Travel(Length);
    }
}