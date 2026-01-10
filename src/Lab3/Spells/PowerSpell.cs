using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class PowerSpell : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        creature.SetStrength(new Damage(creature.Strength.Value + 5));
        return creature;
    }
}