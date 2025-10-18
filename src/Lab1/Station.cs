namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Station : IRouteSegment
{
    private Time Loaded { get; }

    private Speed SpeedLimit { get; }

    public Station(Speed speedLimit, Time loaded)
    {
        SpeedLimit = speedLimit;
        Loaded = loaded;
    }

    public SimulationResult Run(Train train, Integrator integrator)
    {
        return train.Speed > SpeedLimit ? SimulationResult.Fail(Time.Zero(), FailReason.SpeedLimitExceeded) : SimulationResult.Ok(Loaded);
    }
}