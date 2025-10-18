using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Route
{
    private IReadOnlyList<IRouteSegment> Segments { get; }

    private Speed EndSpeedLimit { get; }

    private Integrator Integrator { get; }

    public Route(IEnumerable<IRouteSegment> segments, Speed endSpeedLimit, Integrator integrator)
    {
        Segments = segments.ToList().AsReadOnly();
        EndSpeedLimit = endSpeedLimit;
        Integrator = integrator;
    }

    public SimulationResult Run(Train train)
    {
        var total = Time.Zero();

        foreach (IRouteSegment s in Segments)
        {
            SimulationResult r = s.Run(train, Integrator);
            total += r.Time;
            if (!r.Success)
            {
                return SimulationResult.Fail(total, r.Reason);
            }
        }

        return train.Speed > EndSpeedLimit ? SimulationResult.Fail(total, FailReason.SpeedLimitExceeded) : SimulationResult.Ok(total);
    }
}