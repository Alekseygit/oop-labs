using static System.IO.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public class LocalFilesystem : IFileSystem
{
    public string? ConnectedPath { get; set; }

    public string? CurrentPath { get; set; }

    public void Connect(string address)
    {
        ConnectedPath = address;
        CurrentPath = address;
    }

    public void FileCopy(string sourcePath, string destinationPath)
    {
        sourcePath = Path.GetFullPath(sourcePath);
        destinationPath = Path.GetFullPath(destinationPath);
        string? directory = Path.GetDirectoryName(destinationPath);

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(destinationPath);
        }

        Copy(sourcePath, destinationPath, true);
    }

    public void FileDelete(string path)
    {
        string absolutePath = Path.GetFullPath(path);
        Delete(absolutePath);
    }

    public void FileMove(string sourcePath, string destinationPath)
    {
        sourcePath = Path.GetFullPath(sourcePath);
        destinationPath = Path.GetFullPath(destinationPath);

        string? directory = Path.GetDirectoryName(destinationPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(destinationPath);
        }

        Move(sourcePath, destinationPath, true);
    }

    public void FileRename(string path, string name)
    {
        path = Path.GetFullPath(path);
        string? directory = Path.GetDirectoryName(path);
        if (!Directory.Exists(directory))
            throw new ArgumentException($"Directory {directory} does not exist");
        string filePath = Path.Combine(directory, name);

        Move(path, filePath, true);
    }

    public string[] FileShow(string path)
    {
        // OpenRead(path);
        // ReadAllBytes(path);
        // TODO: make it with separated class
        path = Path.GetFullPath(path);
        string[] result = File.ReadAllLines(path);
        return result;
    }

    public void TreeGoto(string path)
    {
        path = Path.GetFullPath(path);

        CurrentPath = path;
    }

    public void TreeList(int depth)
    {
        if (CurrentPath is null)
        {
            throw new NullReferenceException("CurrentPath is null");
        }

        Console.WriteLine($"    {Path.GetFileName(CurrentPath) ?? CurrentPath}/");

        if (depth == 0) return;

        string[] directories = Directory.GetDirectories(CurrentPath);
        foreach (string dir in directories)
        {
            TreeList(depth - 1);
        }

        string[] files = Directory.GetFiles(CurrentPath);
        foreach (string file in files)
        {
            Console.WriteLine($"      {Path.GetFileName(file)}");
        }
    }
}