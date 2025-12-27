using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class InMemoryArchiver : IArchiver
{
    public InMemoryArchiver()
    {
        Messages = new Collection<Message>();
    }

    public Collection<Message> Messages { get; private set; }

    public void Archive(Message message)
    {
        Messages.Add(message);
    }
}