namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public interface IFormatter
{
    void WriteHeader(string header);

    void WriteBody(string body);

    void WriteImportance(Importance importance);

    void WriteMessage(Message message);
}