using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core;

public class Controller
{
    public IFileSystem? FileSystem { get; private set; }

    public CommandResult Connect(string address, FileSystemMode? mode = FileSystemMode.Local)
    {
        if (FileSystem is not null)
        {
            return new CommandResult.Fail("Already connected");
        }

        if (mode is not FileSystemMode.Local)
        {
            return new CommandResult.Fail("Unknown mode");
        }

        FileSystem = new LocalFilesystem();

        FileSystem.Connect(address);
        return new CommandResult.Success();
    }

    public CommandResult Disconnect()
    {
        FileSystem = null;
        return new CommandResult.Success();
    }

    public CommandResult FileCopy(string sourcePath, string destinationPath)
    {
        if (FileSystem is null)
        {
            return new CommandResult.Fail("Not connected");
        }

        FileSystem.FileCopy(sourcePath, destinationPath);
        return new CommandResult.Success();
    }

    public CommandResult FileDelete(string path)
    {
        if (FileSystem is null)
        {
            return new CommandResult.Fail("Not connected");
        }

        FileSystem.FileDelete(path);
        return new CommandResult.Success();
    }

    public CommandResult FileMove(string sourcePath, string destinationPath)
    {
        if (FileSystem is null)
        {
            return new CommandResult.Fail("Not connected");
        }

        FileSystem.FileMove(sourcePath, destinationPath);
        return new CommandResult.Success();
    }

    public CommandResult FileRename(string path, string name)
    {
        if (FileSystem is null)
        {
            return new CommandResult.Fail("Not connected");
        }

        FileSystem.FileRename(path, name);
        return new CommandResult.Success();
    }

    public CommandResult FileShow(string path, ShowMode mode)
    {
        if (FileSystem is null)
        {
            return new CommandResult.Fail("Not connected");
        }

        if (mode == ShowMode.Console)
        {
            Console.Write(FileSystem.FileShow(path));
        }
        else
        {
            return new CommandResult.Fail("Unknown mode");
        }

        return new CommandResult.Success();
    }

    public CommandResult TreeGoto(string path)
    {
        if (FileSystem is null)
        {
            return new CommandResult.Fail("Not connected");
        }

        FileSystem.TreeGoto(path);
        return new CommandResult.Success();
    }

    public CommandResult TreeList(int depth)
    {
        if (FileSystem is null)
        {
            return new CommandResult.Fail("Not connected");
        }

        FileSystem.TreeList(depth);
        return new CommandResult.Success();
    }
}