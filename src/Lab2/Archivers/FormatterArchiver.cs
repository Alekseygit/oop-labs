using Itmo.ObjectOrientedProgramming.Lab2.Formatters;
using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class FormatterArchiver : IArchiver
{
    public FormatterArchiver()
    {
        Messages = new Collection<string>();
        Formatter = new MarkdownFormatter();
    }

    public Collection<string> Messages { get; private set; }

    public MarkdownFormatter Formatter { get; }

    public void Archive(Message message)
    {
        Messages.Add(Formatter.FormatMessage(message));
    }
}