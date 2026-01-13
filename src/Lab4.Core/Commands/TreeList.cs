namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class TreeList : ICommand
{
    public int Depth { get; }

    public TreeList(int depth)
    {
        Depth = depth;
    }
}