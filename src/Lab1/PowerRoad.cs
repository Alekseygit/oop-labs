namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class PowerRoad : Road
{
    private Force Force { get; }

    public PowerRoad(Distance length, Force force) : base(length) { Force = force; }

    public override SimulationResult Run(Train train, Integrator integrator)
    {
        if (!train.TryApplyForce(Force))
            return SimulationResult.Fail(Time.Zero(), FailReason.ForceTooHigh);

        return base.Run(train, integrator);
    }
}