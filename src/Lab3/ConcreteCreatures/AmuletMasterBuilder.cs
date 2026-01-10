using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;

public class AmuletMasterBuilder : ICreatureBuilder
{
    private ICreature Creature { get; }

    public AmuletMasterBuilder()
    {
        Creature = new CreatureParameters.Creature(new Health(5), new Damage(2));
        Creature = new MagicShield(Creature);
        Creature = new AttackMastery(Creature);
    }

    public ICreature Build()
    {
        return new AttackMastery(
            new MagicShield(
                new CreatureParameters.Creature(new Health(5), new Damage(2))));
    }
}
