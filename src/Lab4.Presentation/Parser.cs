using Itmo.ObjectOrientedProgramming.Lab4.Core;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Handlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class Parser
{
    private readonly ICommandHandler _handlersChain;

    private readonly Controller _controller = new Controller();

    public Parser()
    {
        _handlersChain = new ConnectHandler(
                         new DisconnectHandler(
                         new FileCopyHandler(
                         new FileDeleteHandler(
                         new FileMoveHandler(
                         new FileRenameHandler(
                         new FileShowHandler(
                         new TreeGotoHandler(
                         new TreeListHandler(null)))))))));
    }

    public Parser(ICommandHandler handlersChain)
    {
        _handlersChain = handlersChain;
    }

    public CommandResult Parse(string? command = null)
    {
        command ??= Console.ReadLine();

        ArgumentNullException.ThrowIfNull(command);

        List<string> arguments = command.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

        ICommand parsedCommand = _handlersChain.IsHandleableCommand(arguments)
            ? _handlersChain.Handle(arguments, _controller)
            : throw new ArgumentException($"Unknown command: {command}");

        return parsedCommand.Execute();
    }
}