namespace Itmo.ObjectOrientedProgramming.Lab1;

public readonly record struct Time
{
    public double Value { get; }

    public Time(double t)
    {
        if (double.IsNaN(t) || double.IsInfinity(t) || t < 0)
            throw new ArgumentOutOfRangeException(nameof(t));
        Value = t;
    }

    public static Time Zero()
    {
        return new Time(0);
    }

    public static Time Sum(Time t1, Time t2) => new(t1.Value + t2.Value);
}
