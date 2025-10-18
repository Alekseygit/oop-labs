namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public readonly record struct Mass
{
    public double Value { get; }

    public Mass(double mass)
    {
        if (double.IsNaN(mass) || double.IsInfinity(mass) || mass <= 0)
            throw new ArgumentOutOfRangeException(nameof(mass));
        Value = mass;
    }
}