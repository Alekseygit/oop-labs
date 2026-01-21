using Itmo.ObjectOrientedProgramming.Lab3.BattleParameters;
using Itmo.ObjectOrientedProgramming.Lab3.BattleParameters.Player;
using Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;
using Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class FunctionalTests
{
    [Fact]
    public void EmptyGame_Draw()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.Draw>(result);
    }

    [Fact]
    public void SimpleGame_Player2win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var factory = new CreatureBuilderFactory();
        ICreatureBuilder mimicBuilder = factory.CreateMimicChestBuilder();
        ICreatureBuilder immortalHorrorBuilder = factory.CreateImmortalHorrorBuilder();

        player1.AddCreature(new Creature(new Health(1), new Damage(1)));
        player2.AddCreature(new Creature(new Health(100), new Damage(10)));

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinSecondPlayer>(result);
    }

    [Fact]
    public void MimicsAgainstHorror_Player2win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var factory = new CreatureBuilderFactory();
        ICreatureBuilder mimicBuilder = factory.CreateMimicChestBuilder();
        ICreatureBuilder immortalHorrorBuilder = factory.CreateImmortalHorrorBuilder();

        player1.AddCreature(mimicBuilder.Build());
        player1.AddCreature(mimicBuilder.Build());
        player1.AddCreature(mimicBuilder.Build());
        player1.AddCreature(mimicBuilder.Build());
        player1.AddCreature(mimicBuilder.Build());

        player2.AddCreature(immortalHorrorBuilder.Build());
        player2.AddCreature(immortalHorrorBuilder.Build());
        player2.AddCreature(immortalHorrorBuilder.Build());
        player2.AddCreature(immortalHorrorBuilder.Build());
        player2.AddCreature(immortalHorrorBuilder.Build());

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinSecondPlayer>(result);
    }

    [Fact]
    public void BigBattle_Player1win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var factory = new CreatureBuilderFactory();
        ICreatureBuilder mimicBuilder = factory.CreateMimicChestBuilder();
        ICreatureBuilder immortalHorrorBuilder = factory.CreateImmortalHorrorBuilder();
        ICreatureBuilder amuletMaserBuilder = factory.CreateAmuletMasterBuilder();

        player2.AddCreature(mimicBuilder.Build());
        player2.AddCreature(mimicBuilder.Build());
        player2.AddCreature(immortalHorrorBuilder.Build());
        player2.AddCreature(immortalHorrorBuilder.Build());
        player2.AddCreature(immortalHorrorBuilder.Build());
        player2.AddCreature(amuletMaserBuilder.Build());
        player1.AddCreature(new Creature(new Health(1), new Damage(5)));
        player1.AddCreature(new Creature(new Health(3), new Damage(4)));
        player1.AddCreature(new Creature(new Health(12), new Damage(8)));
        player1.AddCreature(new Creature(new Health(14), new Damage(3)));
        player1.AddCreature(new Creature(new Health(2), new Damage(9)));
        player1.AddCreature(new Creature(new Health(12), new Damage(5)));
        player1.AddCreature(new Creature(new Health(10), new Damage(4)));

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinFirstPlayer>(result);
    }
}
