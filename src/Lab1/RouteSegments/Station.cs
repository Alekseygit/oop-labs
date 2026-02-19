using Itmo.ObjectOrientedProgramming.Lab1.FailReasons;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public sealed class Station : IRouteSegment
{
    private readonly Time _loaded;

    private readonly Speed _speedLimit;

    public Station(Speed speedLimit, Time loaded)
    {
        _speedLimit = speedLimit;
        _loaded = loaded;
    }

    public RouteSegmentRunResult Run(Train train)
    {
        return train.Speed > _speedLimit ? new RouteSegmentRunResult.Fail(Time.Zero(), new SpeedLimitExceeded()) : new RouteSegmentRunResult.Success(_loaded);
    }
}