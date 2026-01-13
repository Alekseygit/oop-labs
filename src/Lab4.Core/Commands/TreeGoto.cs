namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeGoto : ICommand
{
    public string Path { get; }

    public TreeGoto(string path)
    {
        Path = path;
    }
}