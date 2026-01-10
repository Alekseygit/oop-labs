using Itmo.ObjectOrientedProgramming.Lab3.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modificators;

public class MagicShield : ICreature
{
    private bool _isActive;

    public Health Health => _creature.Health;

    public Damage Strength => _creature.Strength;

    public IAbility? Ability => _creature.Ability;

    public bool IsAlive()
    {
        return _creature.IsAlive();
    }

    public MagicShield(ICreature creature)
    {
        _creature = creature;
        _isActive = true;
    }

    public DefenseResult Defense(Damage strength)
    {
        if (!_isActive) return _creature.Defense(strength);
        _isActive = false;
        return _creature.Defense(new Damage(0));
    }

    public DefenseResult AttackCreature(ICreature creature)
    {
        return _creature.AttackCreature(creature);
    }

    public void SetHealth(Health health)
    {
        _creature.SetHealth(health);
    }

    public void SetStrength(Damage strength)
    {
        _creature.SetStrength(strength);
    }

    private readonly ICreature _creature;
}