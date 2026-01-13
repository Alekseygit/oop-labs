namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileMove : ICommand
{
    public string SourcePath { get; }

    public string DestinationPath { get; }

    public FileMove(string sourcePath, string destinationPath)
    {
        sourcePath = Path.GetFullPath(sourcePath);
        destinationPath = Path.GetFullPath(destinationPath);
    }
}