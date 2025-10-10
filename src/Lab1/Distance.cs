namespace Itmo.ObjectOrientedProgramming.Lab1;

public readonly record struct Distance
{
    public double Value { get; }

    public Distance(double d)
    {
        if (double.IsNaN(d) || double.IsInfinity(d) || d < 0)
            throw new ArgumentOutOfRangeException(nameof(d));
        Value = d;
    }
}
