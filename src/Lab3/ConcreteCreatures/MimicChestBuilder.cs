using Itmo.ObjectOrientedProgramming.Lab3.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;

public class MimicChestBuilder : ICreatureBuilder
{
    private readonly Health _health = new(1);

    private readonly Damage _damage = new(6);

    private readonly IAbility _ability = new MimicChestAbility();

    public ICreature Build()
    {
        return new Creature(_health, _damage, _ability);
    }
}