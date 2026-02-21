using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class User : IDestination
{
    public string Name { get; }

    private readonly Collection<ReceivedMessage> _messages;

    public User(string name)
    {
        Name = name;
        _messages = new Collection<ReceivedMessage>();
    }

    public void ReceiveMessage(Message message)
    {
        _messages.Add(new ReceivedMessage(message));
    }

    public void Read(ReceivedMessage message)
    {
        message.Read();
    }

    public IReadOnlyList<ReceivedMessage> GetMessages()
    {
        return _messages.AsReadOnly<ReceivedMessage>();
    }
}