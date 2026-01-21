namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileDelete : ICommand
{
    private readonly Controller _controller;

    public string Path { get; }

    public FileDelete(string path, Controller controller)
    {
        Path = path;
        _controller = controller;
    }

    public CommandResult Execute()
    {
        return _controller.FileDelete(Path);
    }
}