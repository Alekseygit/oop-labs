using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Route
{
    private IReadOnlyList<IRouteSegment> Segments { get; }

    private Speed EndSpeedLimit { get; }

    public Route(IEnumerable<IRouteSegment> segments, Speed endSpeedLimit)
    {
        Segments = segments.ToList().AsReadOnly();
        EndSpeedLimit = endSpeedLimit;
    }

    public ISimulationResult Run(Train train)
    {
        var total = Time.Zero();

        foreach (IRouteSegment s in Segments)
        {
            ISimulationResult r = s.Run(train);
            total += r.Time;
            if (!r.Success)
            {
                return SimulationResult.Fail(total, r.Reason);
            }
        }

        return train.Speed > EndSpeedLimit ? SimulationResult.Fail(total, FailReason.SpeedLimitExceeded) : SimulationResult.Ok(total);
    }
}