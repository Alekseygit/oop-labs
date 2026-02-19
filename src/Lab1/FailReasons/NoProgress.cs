namespace Itmo.ObjectOrientedProgramming.Lab1.FailReasons;

public class NoProgress : IFailReason
{
    public string Message { get; }

    public NoProgress(string reason)
    {
        Message = reason;
    }

    public NoProgress()
    {
        Message = "No message";
    }
}