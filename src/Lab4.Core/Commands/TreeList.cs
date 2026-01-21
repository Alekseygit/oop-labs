namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class TreeList : ICommand
{
    private readonly Controller _controller;

    public int Depth { get; }

    public TreeList(int depth, Controller controller)
    {
        Depth = depth;
        _controller = controller;
    }

    public CommandResult Execute()
    {
        return _controller.TreeList(Depth);
    }
}