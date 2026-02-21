using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class Topic : IDestination
{
    public Topic(string name)
    {
        Name = name;
        _members = new Collection<IDestination>();
    }

    public string Name { get; }

    private readonly Collection<IDestination> _members;

    public void Add(IDestination member)
    {
        _members.Add(member);
    }

    public void ReceiveMessage(Message message)
    {
        foreach (IDestination member in _members)
            member.ReceiveMessage(message);
    }
}