using Itmo.ObjectOrientedProgramming.Lab1.Physics;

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

    public SimulationResult Run(Train train, Integrator integrator)
    {
        return !train.TryApplyForce(Force) ? SimulationResult.Fail(Time.Zero(), FailReason.ForceTooHigh) : integrator.Travel(train, Length);
    }
}