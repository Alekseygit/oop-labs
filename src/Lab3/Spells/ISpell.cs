namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public interface ISpell
{
    ICreature Apply(ICreature creature);
}