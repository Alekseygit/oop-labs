namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public readonly record struct Distance
{
    public double Value { get; }

    public Distance(double distance)
    {
        if (double.IsNaN(distance) || double.IsInfinity(distance) || distance < 0)
            throw new ArgumentOutOfRangeException(nameof(distance));
        Value = distance;
    }
}
