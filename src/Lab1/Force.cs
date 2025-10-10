namespace Itmo.ObjectOrientedProgramming.Lab1;

public readonly record struct Force
{
    public double Value { get; }

    public Force(double f)
    {
        if (double.IsNaN(f) || double.IsInfinity(f))
            throw new ArgumentOutOfRangeException(nameof(f));

        Value = f;
    }
}