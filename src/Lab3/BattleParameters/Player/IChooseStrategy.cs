namespace Itmo.ObjectOrientedProgramming.Lab3.BattleParameters.Player;

public interface IChooseStrategy
{
    ICreature? Choose(ICollection<ICreature> creatures);
}