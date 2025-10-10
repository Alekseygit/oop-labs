namespace Itmo.ObjectOrientedProgramming.Lab1;

public readonly record struct Mass
{
    public double Value { get; }

    public Mass(double m)
    {
        if (double.IsNaN(m) || double.IsInfinity(m) || m <= 0)
            throw new ArgumentOutOfRangeException(nameof(m));
        Value = m;
    }
}