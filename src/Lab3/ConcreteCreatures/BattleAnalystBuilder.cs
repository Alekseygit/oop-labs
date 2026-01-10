using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;

public class BattleAnalystBuilder : ICreatureBuilder
{
    // private ICreature Creature { get; }
    public BattleAnalystBuilder()
    {
        // Creature = new Creature.Creature(new Health(2), new Damage(4));
    }

    public ICreature Build()
    {
        return new CreatureParameters.Creature(new Health(2), new Damage(4));
    }
}