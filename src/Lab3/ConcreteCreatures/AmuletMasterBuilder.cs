using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;

public class AmuletMasterBuilder : ICreatureBuilder
{
    private readonly Health _health = new(1);
    private readonly Damage _damage = new(6);

    public ICreature Build()
    {
        ICreature creature = new Creature(_health, _damage);
        creature = new MagicShield(creature);
        creature = new AttackMastery(creature);
        return creature;
    }
}
