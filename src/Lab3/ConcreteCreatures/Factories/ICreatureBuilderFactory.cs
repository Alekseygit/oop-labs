namespace Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures.Factories;

public interface ICreatureBuilderFactory
{
    ICreatureBuilder CreateAmuletMasterBuilder();

    ICreatureBuilder CreateAngryFighterBuilder();

    ICreatureBuilder CreateBattleAnalystBuilder();

    ICreatureBuilder CreateImmortalHorrorBuilder();

    ICreatureBuilder CreateMimicChestBuilder();
}