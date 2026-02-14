using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Abilities;

public class BattleAnalystAbility : IAbility
{
    public ICreature OnBeforeAttack(ICreature creature)
    {
        creature.SetStrength(new Damage(creature.Strength.Value + 2));

        return creature;
    }
}