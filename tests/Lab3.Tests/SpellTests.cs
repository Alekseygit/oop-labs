using Itmo.ObjectOrientedProgramming.Lab3.BattleParameters;
using Itmo.ObjectOrientedProgramming.Lab3.BattleParameters.Player;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class SpellTests
{
    [Fact]
    public void PowerSpell_Player1win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var powerSpell = new PowerSpell();

        player1.AddCreature(powerSpell.Apply(new Creature(new Health(5), new Damage(1))));
        player2.AddCreature(new Creature(new Health(5), new Damage(5)));

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinFirstPlayer>(result);
    }

    [Fact]
    public void ProtectionAmulet_Player2win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var protectionAmulet = new ProtectionAmulet();

        player2.AddCreature(protectionAmulet.Apply(new Creature(new Health(5), new Damage(5))));
        player1.AddCreature(new Creature(new Health(5), new Damage(5)));

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinSecondPlayer>(result);
    }

    [Fact]
    public void StaminaSpell_Player1win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var staminaSpell = new StaminaSpell();

        player1.AddCreature(staminaSpell.Apply(new Creature(new Health(1), new Damage(5))));
        player2.AddCreature(new Creature(new Health(5), new Damage(5)));

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinFirstPlayer>(result);
    }

    [Fact]
    public void MagicMirror_Player1win()
    {
        // Arrange
        var player1 = new PlayerTable();
        var player2 = new PlayerTable();
        var magicMirror = new MagicMirror();

        player1.AddCreature(magicMirror.Apply(new Creature(new Health(5), new Damage(1))));
        player2.AddCreature(new Creature(new Health(5), new Damage(5)));

        var battle = new Battle(player1, player2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.WinFirstPlayer>(result);
    }
}