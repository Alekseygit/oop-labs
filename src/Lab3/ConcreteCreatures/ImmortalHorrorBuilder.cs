using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;

public class ImmortalHorrorBuilder : ICreatureBuilder
{
    // private ICreature Creature { get; }
    public ImmortalHorrorBuilder()
    {
        // Creature = new Creature.Creature(new Health(4), new Damage(4));
    }

    public ICreature Build()
    {
        return new CreatureParameters.Creature(new Health(4), new Damage(4));
    }
}