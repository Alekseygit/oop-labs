namespace Itmo.ObjectOrientedProgramming.Lab1;

public readonly record struct Speed
{
    public double Value { get; }

    public Speed(double s)
    {
        if (double.IsNaN(s) || double.IsInfinity(s))
            throw new ArgumentOutOfRangeException(nameof(s));
        Value = s;
    }

    public Speed(Acceleration a, Time t)
    {
        this = new(a.Value * t.Value);
    }

    public static Speed Sum(Speed s1, Speed s2) => new(s1.Value + s2.Value);

    public static bool Bigger(Speed s1, Speed s2) => s1.Value > s2.Value;

    public static bool Less(Speed s1, Speed s2) => s1.Value < s2.Value;
}