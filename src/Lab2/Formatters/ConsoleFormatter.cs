namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class ConsoleFormatter : IFormatter, IDisposable, IAsyncDisposable
{
    private readonly TextWriter _writer;

    private readonly MarkdownFormatter _formatter;

    public ConsoleFormatter(TextWriter? writer = null)
    {
        _writer = writer ?? Console.Out;
        _formatter = new MarkdownFormatter();
    }

    public void WriteHeader(string header)
    {
        _writer.WriteLine(_formatter.FormatHeader(header));
    }

    public void WriteBody(string body)
    {
        _writer.WriteLine(_formatter.FormatBody(body));
    }

    public void WriteImportance(Importance importance)
    {
        _writer.WriteLine(_formatter.FormatImportance(importance));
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
