using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Road : IRouteSegment
{
    private Distance Length { get; }

    public Road(Distance length)
    {
        Length = length;
    }

    public SimulationResult Run(Train train, Integrator integrator)
    {
        return integrator.Travel(train, Length);
    }
}