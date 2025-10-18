using Itmo.ObjectOrientedProgramming.Lab1.Physics;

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

    public void SetSpeed(Speed newSpeed)
    {
        Speed = newSpeed;
    }
}