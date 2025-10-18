using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Train
{
    public Speed Speed { get; private set; }

    public Acceleration Accel { get; private set; }

    public Time Dt { get; }

    private Mass Mass { get; }

    private Force MaxForce { get; }

    public Train(Mass mass, Force maxForce, Time dt) : this(mass, maxForce, dt, new Speed(0), new Acceleration(0)) { }

    public Train(Mass mass, Force maxForce, Time dt, Speed initialSpeed, Acceleration initialAccel)
    {
        Mass = mass;
        MaxForce = maxForce;
        Dt = dt;
        Speed = initialSpeed;
        Accel = initialAccel;
    }

    public bool TryApplyForce(Force force)
    {
        if (Math.Abs(force.Value) > Math.Abs(MaxForce.Value)) return false;
        Accel = Acceleration.Create(force, Mass);
        return true;
    }

    public void SetSpeed(Speed newSpeed) => Speed = newSpeed;

    public ISimulationResult Travel(Distance distance)
    {
        if (distance.Value == 0) return SimulationResult.OkZero;

        double remaining = distance.Value;
        var t = new Time(0);
        Time dt = Dt;

        while (remaining > 0)
        {
            Speed vNextSpeed = Speed + new Speed(Accel, dt);
            if (vNextSpeed < new Speed(0))
                return SimulationResult.Fail(t, FailReason.NegativeSpeed);

            double ds = vNextSpeed.Value * dt.Value;
            if (ds <= 0)
                return SimulationResult.Fail(t, FailReason.NoProgress);

            remaining -= ds;
            SetSpeed(vNextSpeed);
            t += dt;
        }

        return SimulationResult.Ok(t);
    }
}
