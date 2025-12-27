namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class FilteredDestination : IDestination
{
    public FilteredDestination(IDestination destination, Importance importance)
    {
        Destination = destination;
        MinImportance = importance;
    }

    public IDestination Destination { get; private set; }

    public Importance MinImportance { get; private set; }

    public void ReceiveMessage(Message message)
    {
        if (message.Importance >= MinImportance)
        {
            Destination.ReceiveMessage(message);
        }
    }
}