namespace Itmo.ObjectOrientedProgramming.Lab1.FailReasons;

public class SpeedLimitExceeded : IFailReason
{
    public string Message { get; }

    public SpeedLimitExceeded(string reason)
    {
        Message = reason;
    }

    public SpeedLimitExceeded()
    {
        Message = "No message";
    }
}