namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileCopy : ICommand
{
    public string SourcePath { get; }

    public string DestinationPath { get; }

    public FileCopy(string sourcePath, string destinationPath)
    {
        sourcePath = Path.GetFullPath(sourcePath);
        destinationPath = Path.GetFullPath(destinationPath);
    }
}