namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class FileFormatter : IFormatter, IDisposable, IAsyncDisposable
{
    private readonly TextWriter _writer;

    public FileFormatter(string filePath, bool append = true)
    {
        var stream = new FileStream(
            filePath,
            append ? FileMode.Append : FileMode.Create,
            FileAccess.Write,
            FileShare.Read);

        _writer = new StreamWriter(stream) { AutoFlush = true };
    }

    public void WriteHeader(string header)
    {
        _writer.WriteLine($"# {header}");
    }

    public void WriteBody(string body)
    {
        _writer.WriteLine(body);
    }

    public void WriteImportance(Importance importance)
    {
        _writer.WriteLine($"Importance: {importance}");
    }

    public void WriteMessage(Message message)
    {
        WriteHeader(message.Header);
        WriteBody(message.Body);
        WriteImportance(message.Importance);
    }

    public void Dispose()
    {
        _writer.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _writer.DisposeAsync();
    }
}
