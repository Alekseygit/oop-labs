namespace Itmo.ObjectOrientedProgramming.Lab1;

public readonly record struct Acceleration
{
    public double Value { get; }

    public Acceleration(double a)
    {
        if (double.IsNaN(a) || double.IsInfinity(a))
            throw new ArgumentOutOfRangeException(nameof(a));
        Value = a;
    }

    public Acceleration(Force f, Mass m)
    {
        this = new(f.Value / m.Value);
    }
}