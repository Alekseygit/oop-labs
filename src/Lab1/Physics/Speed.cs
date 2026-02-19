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

    public static Speed operator +(Speed speedOne, Speed speedTwo) => new(speedOne.Value + speedTwo.Value);

    public static bool operator >(Speed speedOne, Speed speedTwo) => speedOne.Value > speedTwo.Value;

    public static bool operator <(Speed speedOne, Speed speedTwo) => speedOne.Value < speedTwo.Value;
}