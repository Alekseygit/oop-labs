using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Abilities;

public class ImmortalHorrorAbility : IAbility
{
    private bool _isKilledOnce;

    public ICreature OnLethalDamage(ICreature creature)
    {
        if (!_isKilledOnce)
        {
            return creature;
        }

        _isKilledOnce = true;
        creature.SetHealth(new Health(1));

        return creature;
    }
}