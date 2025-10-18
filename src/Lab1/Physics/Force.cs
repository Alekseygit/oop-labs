namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public readonly record struct Force
{
    public double Value { get; }

    public Force(double force)
    {
        if (double.IsNaN(force) || double.IsInfinity(force))
            throw new ArgumentOutOfRangeException(nameof(force));

        Value = force;
    }
}