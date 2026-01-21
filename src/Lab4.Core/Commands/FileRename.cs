namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileRename : ICommand
{
    private readonly Controller _controller;

    public string Path { get; }

    public string Name { get; }

    public FileRename(string path, string name, Controller controller)
    {
        Path = path;
        Name = name;
        _controller = controller;
    }

    public CommandResult Execute()
    {
        return _controller.FileRename(Path, Name);
    }
}