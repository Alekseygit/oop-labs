using Itmo.ObjectOrientedProgramming.Lab3.BattleParameters.Player;
using Itmo.ObjectOrientedProgramming.Lab3.CreatureParameters;

namespace Itmo.ObjectOrientedProgramming.Lab3.BattleParameters;

public class Battle
{
    private int _roundNumber;

    private BattleResult? _result;

    private PlayerTable Player1 { get; }

    private PlayerTable Player2 { get; }

    public Battle(PlayerTable player1, PlayerTable player2)
    {
        Player1 = player1;
        Player2 = player2;
        _roundNumber = 0;
    }

    public BattleResult Fight()
    {
        while (_result is null)
        {
            Round();
        }

        return _result;
    }

    private void Round()
    {
        ICreature? creatureAttacker;
        ICreature? creatureDefender;

        if (_roundNumber % 2 == 1)
        {
            creatureAttacker = Player2.ChooseAttacker();
            creatureDefender = Player1.ChooseDefender();
        }
        else
        {
            creatureAttacker = Player1.ChooseAttacker();
            creatureDefender = Player2.ChooseDefender();
        }

        if ((creatureAttacker is null) && (creatureDefender is null))
        {
            _result = new BattleResult.Draw();
            return;
        }

        if (creatureAttacker is null)
        {
            _roundNumber++;
            return;
        }

        if (creatureDefender is null)
        {
            _result = _roundNumber % 2 == 0 ? new BattleResult.WinFirstPlayer() : new BattleResult.WinSecondPlayer();
            return;
        }

        DefenseResult result = creatureAttacker.AttackCreature(creatureDefender);
        if (result is DefenseResult.Killed)
        {
            if (_roundNumber % 2 == 1)
                Player1.RemoveCreature(creatureDefender);
            else
                Player2.RemoveCreature(creatureDefender);
        }

        _roundNumber++;
    }
}