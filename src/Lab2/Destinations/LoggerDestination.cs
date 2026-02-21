using Itmo.ObjectOrientedProgramming.Lab2.Loggers;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class LoggerDestination : IDestination
{
    private readonly IDestination _destination;

    private readonly ILogger _logger;

    public LoggerDestination(IDestination destination, ILogger logger)
    {
        _destination = destination;
        _logger = logger;
    }

    public void ReceiveMessage(Message message)
    {
        _logger.Log($"Received: {message.Header}");
        _destination.ReceiveMessage(message);
    }
}
