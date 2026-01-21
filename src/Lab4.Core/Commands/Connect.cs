namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class Connect : ICommand
{
    private readonly Controller _controller;

    public string Address { get; }

    public FileSystemMode FileSystemMode { get; }

    public Connect(string address, FileSystemMode fileSystemMode, Controller controller)
    {
        Address = address;
        FileSystemMode = fileSystemMode;
        _controller = controller;
    }

    public CommandResult Execute()
    {
        return _controller.Connect(Address,  FileSystemMode);
    }
}