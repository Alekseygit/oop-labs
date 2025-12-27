namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class LoggerDestination : IDestination
{
    public LoggerDestination(IDestination destination, ILogger logger)
    {
        Destination = destination;
        Logger = logger;
    }

    public IDestination Destination { get; private set; }

    public ILogger Logger { get; private set; }

    public void ReceiveMessage(Message message)
    {
        Logger.Log($"Received: {message.Header}");
        Destination.ReceiveMessage(message);
    }
}
