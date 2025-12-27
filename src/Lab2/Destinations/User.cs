using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class User : IDestination
{
    public User(string name)
    {
        Name = name;
        Messages = new Collection<ReceivedMessage>();
    }

    public string Name { get; }

    public Collection<ReceivedMessage> Messages { get; private set; }

    public void ReceiveMessage(Message message)
    {
        Messages.Add(new ReceivedMessage(message));
    }

    public void Read(ReceivedMessage message)
    {
        message.Read();
    }
}