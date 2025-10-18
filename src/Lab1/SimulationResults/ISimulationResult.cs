using Itmo.ObjectOrientedProgramming.Lab1.Physics;

namespace Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;

public interface ISimulationResult
{
    public static abstract ISimulationResult Ok(Time time);

    public static abstract ISimulationResult Fail(Time time, FailReason reason);
}
