using Itmo.ObjectOrientedProgramming.Lab3.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public interface ICreature
{
    Health Health { get; }

    Damage Strength { get; }

    IAbility? Ability { get; }

    bool IsAlive();

    void SetHealth(Health health);

    void SetStrength(Damage strength);

    DefenseResult Defense(Damage strength);

    DefenseResult AttackCreature(ICreature creature);
}