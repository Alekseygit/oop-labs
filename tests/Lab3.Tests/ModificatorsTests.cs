using Itmo.ObjectOrientedProgramming.Lab3.BattleParameters;
using Itmo.ObjectOrientedProgramming.Lab3.BattleParameters.Player;
using Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures;
using Itmo.ObjectOrientedProgramming.Lab3.ConcreteCreatures.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Modificators;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class ModificatorsTests
{
    [Fact]
    public void MagicShield_Player2win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var factory = new CreatureBuilderFactory();
        ICreatureBuilder mimicBuilder = factory.CreateMimicChestBuilder();
        ICreatureBuilder immortalHorrorBuilder = factory.CreateImmortalHorrorBuilder();
        var creatureWithShield = new MagicShield(new Creature(new Health(1), new Damage(100)));

        player2.AddCreature(creatureWithShield);
        player1.AddCreature(new Creature(new Health(100), new Damage(1)));

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinSecondPlayer>(result);
    }

    [Fact]
    public void AttackMastery_Player2win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var factory = new CreatureBuilderFactory();
        ICreatureBuilder mimicBuilder = factory.CreateMimicChestBuilder();
        ICreatureBuilder immortalHorrorBuilder = factory.CreateImmortalHorrorBuilder();
        var creatureAttackMastery = new AttackMastery(new Creature(new Health(3), new Damage(1)));

        player2.AddCreature(creatureAttackMastery);
        player1.AddCreature(new Creature(new Health(4), new Damage(1)));

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinSecondPlayer>(result);
    }
}