using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;

public class AngryFighterBuilder : ICreatureBuilder
{
    // private ICreature Creature { get; }
    public AngryFighterBuilder()
    {
        // Creature = new Creature.Creature(new Health(1), new Damage(6));
    }

    public ICreature Build()
    {
        return new CreatureParameters.Creature(new Health(1), new Damage(6));
    }
}