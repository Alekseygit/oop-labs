namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class FileFormatter : IFormatter
{
    private readonly string _filePath;

    private readonly MarkdownFormatter _formatter;

    public FileFormatter(string filePath)
    {
        _filePath = filePath;
        _formatter = new MarkdownFormatter();
    }

    public void WriteHeader(string header)
    {
        File.AppendAllText(_filePath, _formatter.FormatHeader(header));
    }

    public void WriteBody(string body)
    {
        File.AppendAllText(_filePath, _formatter.FormatBody(body));
    }

    public void WriteImportance(Importance importance)
    {
        File.AppendAllText(_filePath, _formatter.FormatImportance(importance));
    }

    public void WriteMessage(Message message)
    {
        WriteHeader(message.Header);
        WriteBody(message.Body);
        WriteImportance(message.Importance);
    }
}
