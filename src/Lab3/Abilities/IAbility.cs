namespace Itmo.ObjectOrientedProgramming.Lab3.Abilities;

public interface IAbility
{
    ICreature OnBeforeAttack(ICreature creature)
    {
        return creature;
    }

    ICreature OnLethalDamage(ICreature creature)
    {
        return creature;
    }

    ICreature OnNonLethalDamageTaken(ICreature creature)
    {
        return creature;
    }
}