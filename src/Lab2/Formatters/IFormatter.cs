namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public interface IFormatter
{
    public void WriteHeader(string header);

    public void WriteBody(string body);

    public void WriteImportance(Importance importance);

    public void WriteMessage(Message message);
}