namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Station : IRouteSegment
{
    public Time Loaded { get; }

    public Speed SpeedLimit { get; }

    public Station(Speed speedLimit, Time loaded)
    {
        SpeedLimit = speedLimit;
        Loaded = loaded;
    }

    public SimResult Run(Train train, Integrator integrator)
    {
        if (Speed.Bigger(train.Speed, SpeedLimit))
        {
            return SimResult.Fail(Time.Zero(), FailReason.SpeedLimitExceeded);
        }

        return SimResult.Ok(Loaded);
    }
}