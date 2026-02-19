namespace Itmo.ObjectOrientedProgramming.Lab1.FailReasons;

public class NegativeSpeed : IFailReason
{
    public string Message { get; }

    public NegativeSpeed(string reason)
    {
        Message = reason;
    }

    public NegativeSpeed()
    {
        Message = "No message";
    }
}