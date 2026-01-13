namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileShow : ICommand
{
    public string Path { get; }

    public Mode Mode { get; }

    public FileShow(string path, Mode mode)
    {
        Path = path;
        Mode = mode;
    }
}