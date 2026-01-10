namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures.Factories;

public class CreatureBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder CreateAmuletMasterBuilder()
    {
        return new AmuletMasterBuilder();
    }

    public ICreatureBuilder CreateAngryFighterBuilder()
    {
        return new AngryFighterBuilder();
    }

    public ICreatureBuilder CreateBattleAnalystBuilder()
    {
        return new BattleAnalystBuilder();
    }

    public ICreatureBuilder CreateImmortalHorrorBuilder()
    {
        return new ImmortalHorrorBuilder();
    }

    public ICreatureBuilder CreateMimicChestBuilder()
    {
        return new MimicChestBuilder();
    }
}