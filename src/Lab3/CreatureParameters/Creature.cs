using Itmo.ObjectOrientedProgramming.Lab3.Abilities;

namespace Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

public sealed class Creature : ICreature
{
    public Health Health { get; private set; }

    public Damage Strength { get; private set; }

    public IAbility? Ability { get; }

    public Creature(Health health, Damage damage, IAbility? ability)
    {
        Health = health;
        Strength = damage;
        Ability = ability;
    }

    public Creature(Health health, Damage damage)
    {
        Health = health;
        Strength = damage;
        Ability = null;
    }

    public bool IsAlive()
    {
        return Health.Value > 0;
    }

    public DefenseResult Defense(Damage strength)
    {
        if (!IsAlive()) return new DefenseResult.AlreadyDead();
        Health = new Health(Health.Value - strength.Value);
        if (IsAlive())
        {
            Ability?.OnNonLethalDamageTaken(this);
            return new DefenseResult.Alive();
        }

        Ability?.OnLethalDamage(this);
        return IsAlive() ? new DefenseResult.Alive() : new DefenseResult.Killed();
    }

    public DefenseResult AttackCreature(ICreature creature)
    {
        Ability?.OnBeforeAttack(this);
        return creature.Defense(Strength);
    }

    public void SetHealth(Health health)
    {
        Health = health;
    }

    public void SetStrength(Damage strength)
    {
        Strength = strength;
    }
}