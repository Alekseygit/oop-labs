namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileRename : ICommand
{
    public string Path { get; }

    public string Name { get; }

    public FileRename(string path, string name)
    {
        Path = path;
        Name = name;
    }
}