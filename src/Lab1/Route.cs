namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Route
{
    public IReadOnlyList<IRouteSegment> Segments { get; }

    public Speed EndSpeedLimit { get; }

    public Integrator Integrator { get; }

    public Route(IEnumerable<IRouteSegment> segments, Speed endSpeedLimit, Integrator integrator)
    {
        Segments = segments.ToList().AsReadOnly();
        EndSpeedLimit = endSpeedLimit;
        Integrator = integrator;
    }

    public SimResult Run(Train train)
    {
        var total = Time.Zero();

        foreach (IRouteSegment s in Segments)
        {
            SimResult r = s.Run(train, Integrator);
            total = Time.Sum(total, r.Time);
            if (!r.Success)
            {
                return SimResult.Fail(total, r.Reason);
            }
        }

        if (Speed.Bigger(train.Speed, EndSpeedLimit))
        {
            return SimResult.Fail(total, FailReason.SpeedLimitExceeded);
        }

        return SimResult.Ok(total);
    }
}