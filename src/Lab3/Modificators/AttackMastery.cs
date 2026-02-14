using Itmo.ObjectOrientedProgramming.Lab3.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modificators;

public class AttackMastery : ICreature
{
    private readonly ICreature _creature;

    public Health Health => _creature.Health;

    public Damage Strength => _creature.Strength;

    public IAbility? Ability => _creature.Ability;

    public AttackMastery(ICreature creature)
    {
        _creature = creature;
    }

    public bool IsAlive()
    {
        return _creature.IsAlive();
    }

    public void SetHealth(Health health)
    {
        _creature.SetHealth(health);
    }

    public void SetStrength(Damage strength)
    {
        _creature.SetStrength(strength);
    }

    public DefenseResult Defense(Damage strength)
    {
        return _creature.Defense(strength);
    }

    public DefenseResult AttackCreature(ICreature creature)
    {
        DefenseResult result = _creature.AttackCreature(creature);
        if (creature.IsAlive())
        {
            result = _creature.AttackCreature(creature);
        }

        return result;
    }
}