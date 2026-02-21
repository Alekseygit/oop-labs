namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters.InnerFormatters;

public interface IInnerFormatter
{
    string FormatHeader(string header);

    string FormatBody(string body);

    string FormatImportance(Importance importance);

    string FormatMessage(Message message);
}