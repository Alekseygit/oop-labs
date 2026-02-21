using Itmo.ObjectOrientedProgramming.Lab2.Formatters.InnerFormatters;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class ConsoleFormatter : IFormatter
{
    private readonly TextWriter _writer;

    private readonly IInnerFormatter _formatter;

    public ConsoleFormatter(IInnerFormatter formatter)
    {
        _writer = Console.Out;
        _formatter = formatter;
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
}
