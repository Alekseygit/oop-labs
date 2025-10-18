namespace Itmo.ObjectOrientedProgramming.Lab1;

public interface IRouteSegment
{
    SimulationResult Run(Train train, Integrator integrator);
}