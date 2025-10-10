namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Road : IRouteSegment
{
    public Distance Length { get; }

    public Road(Distance length)
    {
        Length = length;
    }

    public virtual SimResult Run(Train train, Integrator integrator) => integrator.Travel(train, Length);
}