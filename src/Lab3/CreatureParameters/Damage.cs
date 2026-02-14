namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

public record Damage
{
    public int Value { get; }

    public Damage(int value)
    {
        Value = value;
    }
}