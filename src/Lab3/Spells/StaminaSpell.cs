using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class StaminaSpell : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        creature.SetHealth(new Health(creature.Health.Value + 5));
        return creature;
    }
}