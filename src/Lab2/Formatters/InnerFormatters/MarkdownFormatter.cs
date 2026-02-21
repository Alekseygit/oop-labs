namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters.InnerFormatters;

public class MarkdownFormatter : IInnerFormatter
{
    public string FormatHeader(string header)
    {
        return $"# {header}";
    }

    public string FormatBody(string body)
    {
        return body;
    }

    public string FormatImportance(Importance importance)
    {
        return $"Importance: {importance}";
    }

    public string FormatMessage(Message message)
    {
        return FormatHeader(message.Header) + "/n" + FormatBody(message.Body) + "/n" + FormatImportance(message.Importance);
    }
}