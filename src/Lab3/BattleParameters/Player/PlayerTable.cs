using Itmo.ObjectOrientedProgramming.Lab3.BattleParameters.Player.ChooseStrategies;
using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab3.BattleParameters.Player;

public class PlayerTable
{
    private const int CreaturesCount = 7;

    public PlayerTable()
    {
        _chooseDefenderStrategy = new RandomChooseStrategy();
        _chooseAttackerStrategy = new RandomChooseStrategy();
    }

    public PlayerTable(IChooseStrategy chooseDefenderStrategy, IChooseStrategy chooseAttackerStrategy)
    {
        _chooseDefenderStrategy = chooseDefenderStrategy;
        _chooseAttackerStrategy = chooseAttackerStrategy;
    }

    public Collection<ICreature> Slots => Creatures;

    private Collection<ICreature> Creatures { get; } = [];

    private readonly IChooseStrategy _chooseDefenderStrategy;

    private readonly IChooseStrategy _chooseAttackerStrategy;

    public void AddCreature(ICreature creature)
    {
        if (Creatures.Count < CreaturesCount)
        {
            Creatures.Add(creature);
        }
    }

    public void RemoveCreature(ICreature creature)
    {
        Creatures.Remove(creature);
    }

    public ICreature? ChooseDefender()
    {
        ICreature? defender = _chooseDefenderStrategy.Choose(Creatures);
        return defender;
    }

    public ICreature? ChooseAttacker()
    {
        ICreature? attacker = _chooseAttackerStrategy.Choose(Creatures);
        return attacker;
    }
}