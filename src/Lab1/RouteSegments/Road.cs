using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Road : IRouteSegment
{
    private Distance Length { get; }

    public Road(Distance length)
    {
        Length = length;
    }

    public RouteSegmentRunResult Run(Train train)
    {
        return train.Travel(Length);
    }
}