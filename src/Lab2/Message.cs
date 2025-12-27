namespace Itmo.ObjectOrientedProgramming.Lab2;

public class Message
{
    public string Header { get; }

    public string Body { get; }

    public Importance Importance { get; }

    public Message(string header, string body, Importance importance)
    {
        Header = header;
        Body = body;
        Importance = importance;
    }
}
