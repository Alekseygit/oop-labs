using Itmo.ObjectOrientedProgramming.Lab4.Core;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Handlers;

public class TreeListHandler : ICommandHandler
{
    public ICommandHandler? Next { get; set; }

    public TreeListHandler(ICommandHandler? next)
    {
        Next = next;
    }

    public bool CanHandle(IList<string> arguments)
    {
        return arguments is ["tree", "list", "-d", _];
    }

    public bool IsHandleableCommand(IList<string> arguments)
    {
        return Next == null ? CanHandle(arguments) : CanHandle(arguments) || Next.IsHandleableCommand(arguments);
    }

    public ICommand Handle(IList<string> arguments, Controller controller)
    {
        if (!CanHandle(arguments))
            return Next == null ? throw new InvalidOperationException("not a correct command") : Next.Handle(arguments, controller);

        return new TreeList(int.Parse(arguments[3]), controller);
    }
}