using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class InMemoryArchiver : IArchiver
{
    private readonly Collection<Message> _messages;

    public InMemoryArchiver()
    {
        _messages = new Collection<Message>();
    }

    public void Archive(Message message)
    {
        _messages.Add(message);
    }
}