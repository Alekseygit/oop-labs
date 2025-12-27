using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class Topic : IDestination
{
    public Topic(string name)
    {
        Name = name;
        Members = new Collection<IDestination>();
    }

    public string Name { get; }

    public Collection<IDestination> Members { get; private set; }

    public void Add(IDestination member)
    {
        Members.Add(member);
    }

    public void ReceiveMessage(Message message)
    {
        foreach (IDestination member in Members)
            member.ReceiveMessage(message);
    }
}