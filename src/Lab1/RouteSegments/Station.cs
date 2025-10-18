using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public sealed class Station : IRouteSegment
{
    private Time Loaded { get; }

    private Speed SpeedLimit { get; }

    public Station(Speed speedLimit, Time loaded)
    {
        SpeedLimit = speedLimit;
        Loaded = loaded;
    }

    public ISimulationResult Run(Train train)
    {
        return train.Speed > SpeedLimit ? SimulationResult.Fail(Time.Zero(), FailReason.SpeedLimitExceeded) : SimulationResult.Ok(Loaded);
    }
}