using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirror : ISpell
{
    public ICreature Apply(ICreature creature)
    {
        Health health = creature.Health;
        creature.SetHealth(new Health(creature.Strength.Value));
        creature.SetStrength(new Damage(health.Value));
        return creature;
    }
}