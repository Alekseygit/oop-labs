namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeGoto : ICommand
{
    private readonly Controller _controller;

    public string Path { get; }

    public TreeGoto(string path, Controller controller)
    {
        Path = path;
        _controller = controller;
    }

    public CommandResult Execute()
    {
        return _controller.TreeGoto(Path);
    }
}