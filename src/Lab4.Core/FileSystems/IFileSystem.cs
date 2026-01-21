namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public interface IFileSystem
{
    void Connect(string address);

    void FileCopy(string sourcePath, string destinationPath);

    void FileDelete(string path);

    void FileMove(string sourcePath, string destinationPath);

    void FileRename(string path, string name);

    string[] FileShow(string path);

    void TreeGoto(string path);

    void TreeList(int depth);
}