using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class Group : IDestination
{
    private readonly Collection<IDestination> _members;

    public Group()
    {
        _members = new Collection<IDestination>();
    }

    public void Add(IDestination member)
    {
        _members.Add(member);
    }

    public void ReceiveMessage(Message message)
    {
        foreach (IDestination member in _members)
        {
            member.ReceiveMessage(message);
        }
    }
}