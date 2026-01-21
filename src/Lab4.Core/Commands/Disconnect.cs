namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class Disconnect : ICommand
{
    private readonly Controller _controller;

    public Disconnect(Controller controller)
    {
        _controller = controller;
    }

    public CommandResult Execute()
    {
        return _controller.Disconnect();
    }
}