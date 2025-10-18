namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public interface IRouteSegment
{
    SimulationResult Run(Train train, Integrator integrator);
}