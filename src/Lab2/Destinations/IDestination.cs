namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public interface IDestination
{
    void ReceiveMessage(Message message);
}