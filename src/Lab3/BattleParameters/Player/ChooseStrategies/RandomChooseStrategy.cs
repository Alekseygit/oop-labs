using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3.BattleParameters.Player.ChooseStrategies;

public class RandomChooseStrategy : IChooseStrategy
{
    public ICreature? Choose(ICollection<ICreature> creatures)
    {
        if (creatures.Count == 0)
            return null;

        int index = RandomNumberGenerator.GetInt32(0, creatures.Count);

        return creatures.ElementAt(index);
    }
}