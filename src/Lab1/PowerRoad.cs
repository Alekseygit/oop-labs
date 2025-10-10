namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class PowerRoad : Road
{
    public Force Force { get; }

    public PowerRoad(Distance length, Force force) : base(length) { Force = force; }

    public override SimResult Run(Train train, Integrator integrator)
    {
        if (!train.TryApplyForce(Force))
            return SimResult.Fail(Time.Zero(), FailReason.ForceTooHigh);

        return base.Run(train, integrator);
    }
}