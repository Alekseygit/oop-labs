namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class FilteredDestination : IDestination
{
    private readonly IDestination _destination;

    private readonly Importance _minImportance;

    public FilteredDestination(IDestination destination, Importance importance)
    {
        _destination = destination;
        _minImportance = importance;
    }

    public void ReceiveMessage(Message message)
    {
        if (message.Importance >= _minImportance)
        {
            _destination.ReceiveMessage(message);
        }
    }
}