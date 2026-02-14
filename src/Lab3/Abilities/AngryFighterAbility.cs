using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Abilities;

public class AngryFighterAbility : IAbility
{
    public ICreature OnNonLethalDamageTaken(ICreature creature)
    {
        creature.SetStrength(new Damage(creature.Strength.Value * 2));

        return creature;
    }
}