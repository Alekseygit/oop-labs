using Itmo.ObjectOrientedProgramming.Lab2.Formatters.InnerFormatters;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class FormatterArchiver : IArchiver
{
    private readonly IList<string> _messages;

    private IInnerFormatter Formatter { get; }

    public FormatterArchiver(IInnerFormatter formatter)
    {
        _messages = [];
        Formatter = formatter;
    }

    public void Archive(Message message)
    {
        _messages.Add(Formatter.FormatMessage(message));
    }

    public IReadOnlyList<string> GetMessages()
    {
        return _messages.AsReadOnly<string>();
    }
}