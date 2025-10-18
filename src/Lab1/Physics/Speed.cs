namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public readonly record struct Speed
{
    public double Value { get; }

    public Speed(double speed)
    {
        if (double.IsNaN(speed) || double.IsInfinity(speed))
            throw new ArgumentOutOfRangeException(nameof(speed));
        Value = speed;
    }

    public Speed(Acceleration acceleration, Time time)
    {
        this = new Speed(acceleration.Value * time.Value);
    }

    public static Speed operator +(Speed speed1, Speed speed2) => new(speed1.Value + speed2.Value);

    public static bool operator >(Speed speed1, Speed speed2) => speed1.Value > speed2.Value;

    public static bool operator <(Speed speed1, Speed speed2) => speed1.Value < speed2.Value;
}