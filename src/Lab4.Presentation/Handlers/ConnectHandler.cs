using Itmo.ObjectOrientedProgramming.Lab4.Core;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Handlers;

public class ConnectHandler : ICommandHandler
{
    public ICommandHandler? Next { get; set; }

    public ConnectHandler(ICommandHandler? next)
    {
        Next = next;
    }

    public bool CanHandle(IList<string> arguments)
    {
        return arguments.Contains("connect");
    }

    public bool IsHandleableCommand(IList<string> arguments)
    {
        return Next == null ? CanHandle(arguments) : CanHandle(arguments) || Next.IsHandleableCommand(arguments);
    }

    public ICommand Handle(IList<string> arguments, Controller controller)
    {
        return !CanHandle(arguments)
            ? Next == null ? throw new InvalidOperationException("not a correct command") : Next.Handle(arguments, controller)
            : new Connect(arguments[1], (arguments[3] == "local") ? FileSystemMode.Local : throw new NotImplementedException("mode not implemented"), controller);
    }
}