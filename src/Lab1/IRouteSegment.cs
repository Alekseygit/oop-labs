namespace Itmo.ObjectOrientedProgramming.Lab1;

public interface IRouteSegment
{
    SimResult Run(Train train, Integrator integrator);
}