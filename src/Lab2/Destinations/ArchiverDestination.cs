using Itmo.ObjectOrientedProgramming.Lab2.Archivers;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class ArchiverDestination : IDestination
{
    public ArchiverDestination(IArchiver archiver)
    {
        Archiver = archiver;
    }

    public IArchiver Archiver { get; }

    public void ReceiveMessage(Message message)
    {
        Archiver.Archive(message);
    }
}