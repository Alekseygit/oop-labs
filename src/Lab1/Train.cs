using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Train
{
    public Speed Speed { get; private set; }

    public Acceleration Acceleration { get; private set; }

    public Time DeltaTime { get; }

    private Mass Mass { get; }

    private Force MaxForce { get; }

    public Train(Mass mass, Force maxForce, Time deltaTime) : this(mass, maxForce, deltaTime, new Speed(0), new Acceleration(0)) { }

    public Train(Mass mass, Force maxForce, Time deltaTime, Speed initialSpeed, Acceleration initialAcceleration)
    {
        Mass = mass;
        MaxForce = maxForce;
        DeltaTime = deltaTime;
        Speed = initialSpeed;
        Acceleration = initialAcceleration;
    }

    public bool TryApplyForce(Force force)
    {
        if (Math.Abs(force.Value) > Math.Abs(MaxForce.Value)) return false;
        Acceleration = Acceleration.Create(force, Mass);
        return true;
    }

    public void SetSpeed(Speed newSpeed)
    {
        Speed = newSpeed;
    }

    public RouteSegmentRunResult Travel(Distance distance)
    {
        if (distance.Value == 0)
            return new RouteSegmentRunResult.Success(Time.Zero());

        double remaining = distance.Value;
        var t = new Time(0);
        Time dt = DeltaTime;

        while (remaining > 0)
        {
            Speed vNextSpeed = Speed + new Speed(Acceleration, dt);
            if (vNextSpeed < new Speed(0))
                return new RouteSegmentRunResult.Fail(t, FailReason.NegativeSpeed);

            double ds = vNextSpeed.Value * dt.Value;
            if (ds <= 0)
                return new RouteSegmentRunResult.Fail(t, FailReason.NoProgress);

            remaining -= ds;
            SetSpeed(vNextSpeed);
            t += dt;
        }

        return new RouteSegmentRunResult.Success(t);
    }
}
