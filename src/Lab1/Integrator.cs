namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Integrator
{
    public SimResult Travel(Train train, Distance distance)
    {
        if (distance.Value == 0) return SimResult.OkZero;

        double remaining = distance.Value;
        var t = new Time(0);
        Time dt = train.Dt;

        while (remaining > 0)
        {
            var vNextSpeed = Speed.Sum(train.Speed, new Speed(train.Accel, dt));
            if (Speed.Less(vNextSpeed, new Speed(0)))
                return SimResult.Fail(t, FailReason.NegativeSpeed);

            double ds = vNextSpeed.Value * dt.Value;

            if (ds <= 0)
                return SimResult.Fail(t, FailReason.NoProgress);

            remaining -= ds;
            train.SetSpeed(vNextSpeed);
            t = Time.Sum(t, dt);
        }

        return SimResult.Ok(t);
    }
}