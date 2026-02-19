namespace Itmo.ObjectOrientedProgramming.Lab1.FailReasons;

public class ForceTooHigh : IFailReason
{
    public string Message { get; }

    public ForceTooHigh(string reason)
    {
        Message = reason;
    }

    public ForceTooHigh()
    {
        Message = "No message";
    }
}