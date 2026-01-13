using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using static System.IO.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public class LocalFilesystem : IFileSystem
{
    private bool _isConnected = false;

    public void Connect(string address, Mode mode)
    {
        if (_isConnected)
        {
            throw new InvalidOperationException("Already connected");
        }

        _isConnected = true;
        Directory.SetCurrentDirectory(address);
    }

    public void Disconnect()
    {
        if (!_isConnected)
        {
            throw new InvalidOperationException("Not connected");
        }

        _isConnected = false;
    }

    public void FileCopy(string sourcePath, string destinationPath)
    {
        if (!_isConnected) return;
        Copy(sourcePath, destinationPath);
    }

    public void FileDelete(string path)
    {
        if (!_isConnected) return;
        string absolutePath = Path.GetFullPath(path);
        Delete(absolutePath);
    }

    public void FileMove(string sourcePath, string destinationPath)
    {
        if (!_isConnected) return;
        Move(sourcePath, destinationPath);
    }

    public void FileRename(string path, string name)
    {
        if (!_isConnected) return;
        Move(path, name);
    }

    public void FileShow(string path, Mode mode)
    {
        if (!_isConnected) return;

        // OpenRead(path);
        // ReadAllBytes(path);
        // TODO: make it with separated class
        string[] result = File.ReadAllLines(path);
        Console.WriteLine(result);
    }

    public void TreeGoto(string path)
    {
        if (!_isConnected) return;
        Directory.SetCurrentDirectory(path);
    }

    public void TreeList(string path)
    {
        if (!_isConnected) return;
        string[] result = Directory.GetFileSystemEntries(path);
    }
}