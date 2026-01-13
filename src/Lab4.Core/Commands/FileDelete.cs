namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileDelete : ICommand
{
    public string Path { get; }

    public FileDelete(string path)
    {
        Path = path;
    }
}