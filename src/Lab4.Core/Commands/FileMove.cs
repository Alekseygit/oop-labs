namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileMove : ICommand
{
    private readonly Controller _controller;

    public string SourcePath { get; }

    public string DestinationPath { get; }

    public FileMove(string sourcePath, string destinationPath, Controller controller)
    {
        SourcePath = sourcePath;
        DestinationPath = destinationPath;
        _controller = controller;
    }

    public CommandResult Execute()
    {
        return _controller.FileMove(SourcePath, DestinationPath);
    }
}