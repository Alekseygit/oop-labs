namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public readonly record struct Time
{
    public double Value { get; }

    public Time(double time)
    {
        if (double.IsNaN(time) || double.IsInfinity(time) || time < 0)
            throw new ArgumentOutOfRangeException(nameof(time));
        Value = time;
    }

    public static Time Zero()
    {
        return new Time(0);
    }

    public static Time operator +(Time time1, Time time2) => new(time1.Value + time2.Value);
}
