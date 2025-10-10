namespace Itmo.ObjectOrientedProgramming.Lab1;

public sealed class Train
{
    public Mass Mass { get; }

    public Speed Speed { get; private set; }

    public Acceleration Accel { get; private set; }

    public Force MaxForce { get; }

    public Time Dt { get; }

    public Train(Mass mass, Force maxForce, Time dt) : this(mass, maxForce, dt, new Speed(0), new Acceleration(0)) { }

    public Train(Mass mass, Force maxForce, Time dt, Speed initialSpeed, Acceleration initialAccel)
    {
        Mass = mass;
        MaxForce = maxForce;
        Dt = dt;
        Speed = initialSpeed;
        Accel = initialAccel;
    }

    public bool TryApplyForce(Force f)
    {
        if (Math.Abs(f.Value) > Math.Abs(MaxForce.Value)) return false;
        Accel = new(f, Mass);
        return true;
    }

    public void SetSpeed(Speed newSpeed) => Speed = newSpeed;
}