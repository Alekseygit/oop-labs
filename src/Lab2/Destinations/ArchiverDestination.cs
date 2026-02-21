using Itmo.ObjectOrientedProgramming.Lab2.Archivers;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class ArchiverDestination : IDestination
{
    public ArchiverDestination(IArchiver archiver)
    {
        _archiver = archiver;
    }

    private readonly IArchiver _archiver;

    public void ReceiveMessage(Message message)
    {
        _archiver.Archive(message);
    }
}