using Itmo.ObjectOrientedProgramming.Lab1.FailReasons;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Route
{
    public IReadOnlyList<IRouteSegment> Segments { get; }

    public Speed EndSpeedLimit { get; }

    public Route(IEnumerable<IRouteSegment> segments, Speed endSpeedLimit)
    {
        Segments = segments.ToList().AsReadOnly();
        EndSpeedLimit = endSpeedLimit;
    }

    public RouteRunResult Run(Train train)
    {
        var total = Time.Zero();

        foreach (IRouteSegment s in Segments)
        {
            RouteSegmentRunResult result = s.Run(train);

            switch (result)
            {
                case RouteSegmentRunResult.Success segmentSuccess:
                    total += segmentSuccess.Time;
                    break;
                case RouteSegmentRunResult.Fail segmentFail:
                    total += segmentFail.Time;
                    return new RouteRunResult.Fail(total, segmentFail.Reason);
            }
        }

        return train.Speed > EndSpeedLimit
            ? new RouteRunResult.Fail(total, new SpeedLimitExceeded("on the end of the route"))
            : new RouteRunResult.Success(total);
    }
}