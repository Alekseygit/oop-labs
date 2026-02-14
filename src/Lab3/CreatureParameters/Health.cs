namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

public record Health
{
    public int Value { get; }

    public Health(int value)
    {
        Value = value;
    }

    public bool Alive()
    {
        return Value > 0;
    }
}