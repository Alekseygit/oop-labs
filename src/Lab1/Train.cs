using Itmo.ObjectOrientedProgramming.Lab1.FailReasons;
using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Train
{
    public Speed Speed { get; private set; }

    public Acceleration Acceleration { get; private set; }

    public Time DeltaTime { get; }

    private readonly Mass _mass;

    private readonly Force _maxForce;

    public Train(Mass mass, Force maxForce, Time deltaTime, Speed initialSpeed, Acceleration initialAcceleration)
    {
        _mass = mass;
        _maxForce = maxForce;
        DeltaTime = deltaTime;
        Speed = initialSpeed;
        Acceleration = initialAcceleration;
    }

    public bool TryApplyForce(Force force)
    {
        if (Math.Abs(force.Value) > Math.Abs(_maxForce.Value)) return false;
        Acceleration = Acceleration.Create(force, _mass);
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
        var spentTime = new Time(0);
        Time interval = DeltaTime;

        while (remaining > 0)
        {
            Speed nextSpeed = Speed + new Speed(Acceleration, interval);
            if (nextSpeed < new Speed(0))
                return new RouteSegmentRunResult.Fail(spentTime, new NegativeSpeed());

            double passedDistance = nextSpeed.Value * interval.Value;
            if (passedDistance <= 0)
                return new RouteSegmentRunResult.Fail(spentTime, new NoProgress());

            remaining -= passedDistance;
            SetSpeed(nextSpeed);
            spentTime += interval;
        }

        return new RouteSegmentRunResult.Success(spentTime);
    }
}
