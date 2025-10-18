namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Road : IRouteSegment
{
    private Distance Length { get; }

    public Road(Distance length)
    {
        Length = length;
    }

    public virtual SimulationResult Run(Train train, Integrator integrator)
    {
        return integrator.Travel(train, Length);
    }
}