using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public interface IFileSystem
{
    void Connect(string address, Mode mode);

    void Disconnect();

    void FileCopy(string sourcePath, string destinationPath);

    void FileDelete(string path);

    void FileMove(string sourcePath, string destinationPath);

    void FileRename(string path, string name);

    void FileShow(string path, Mode mode);

    void TreeGoto(string path);

    void TreeList(string path);
}