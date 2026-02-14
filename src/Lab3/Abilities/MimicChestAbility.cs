using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Abilities;

public class MimicChestAbility : IAbility
{
    public ICreature OnBeforeAttack(ICreature creature, ICreature target)
    {
        int health = Math.Max(creature.Health.Value, target.Health.Value);
        int damage = Math.Max(creature.Strength.Value, target.Strength.Value);
        creature.SetHealth(new Health(health));
        creature.SetStrength(new Damage(damage));
        return creature;
    }
}