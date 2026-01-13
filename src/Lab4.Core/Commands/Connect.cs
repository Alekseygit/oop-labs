namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class Connect : ICommand
{
    public string Address { get; }

    public Mode Mode { get; }

    public Connect(string address, Mode mode)
    {
        Address = address;
        Mode = mode;
    }
}