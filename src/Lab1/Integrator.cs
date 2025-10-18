using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Integrator
{
    public SimulationResult Travel(Train train, Distance distance)
    {
        if (distance.Value == 0) return SimulationResult.OkZero;

        double remaining = distance.Value;
        var t = new Time(0);
        Time dt = train.Dt;

        while (remaining > 0)
        {
            Speed vNextSpeed = train.Speed + new Speed(train.Accel, dt);
            if (vNextSpeed < new Speed(0))
                return SimulationResult.Fail(t, FailReason.NegativeSpeed);

            double ds = vNextSpeed.Value * dt.Value;

            if (ds <= 0)
                return SimulationResult.Fail(t, FailReason.NoProgress);

            remaining -= ds;
            train.SetSpeed(vNextSpeed);
            t += dt;
        }

        return SimulationResult.Ok(t);
    }
}