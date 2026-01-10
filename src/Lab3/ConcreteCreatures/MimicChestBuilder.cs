using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;

public class MimicChestBuilder : ICreatureBuilder
{
    // private ICreature Creature { get; }
    public MimicChestBuilder()
    {
        // Creature = new Creature.Creature(new Health(1), new Damage(1));
    }

    public ICreature Build()
    {
        return new CreatureParameters.Creature(new Health(1), new Damage(1));
    }
}