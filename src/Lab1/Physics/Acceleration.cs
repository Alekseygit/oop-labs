namespace Itmo.ObjectOrientedProgramming.Lab1.Physics;

public readonly record struct Acceleration
{
    public double Value { get; }

    public Acceleration(double acceleration)
    {
        if (double.IsNaN(acceleration) || double.IsInfinity(acceleration))
            throw new ArgumentOutOfRangeException(nameof(acceleration));
        Value = acceleration;
    }

    public static Acceleration Create(Force force, Mass mass)
    {
        double value = force.Value / mass.Value;
        return new Acceleration(value);
    }
}