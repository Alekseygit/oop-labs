using Itmo.ObjectOrientedProgramming.Lab4.Core;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Handlers;

public interface ICommandHandler
{
    bool CanHandle(IList<string> arguments);

    ICommand Handle(IList<string> arguments, Controller controller);

    bool IsHandleableCommand(IList<string> arguments);
}