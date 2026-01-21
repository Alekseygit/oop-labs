namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileShow : ICommand
{
    private readonly Controller _controller;

    public string Path { get; }

    public ShowMode ShowMode { get; }

    public FileShow(string path, ShowMode showMode, Controller controller)
    {
        Path = path;
        ShowMode = showMode;
        _controller = controller;
    }

    public CommandResult Execute()
    {
        return _controller.FileShow(Path, ShowMode);
    }
}