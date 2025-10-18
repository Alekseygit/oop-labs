using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Xunit;
using static System.Math;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TestsFromTask
{
    public static Train CreateTrain(
        double massKg = 1000,
        double maxForce = 10000,
        double dtSec = 0.1,
        double initialSpeed = 0,
        double initialAccel = 0)
    {
        var mass = new Mass(massKg);
        var maxF = new Force(maxForce);
        var dt = new Time(dtSec);
        var v0 = new Speed(Max(0, initialSpeed));
        var a0 = new Acceleration(initialAccel);
        return new Train(mass, maxF, dt, v0, a0);
    }

    [Fact]
    public void PowerRoadThenRoad_Success()
    {
        Train train = CreateTrain();
        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(1000)),
                new Road(new Distance(20)),
            },
            endSpeedLimit: new Speed(100),
            integrator: new Integrator());

        SimulationResult r = route.Run(train);

        Assert.True(r.Success);
    }

    [Fact]
    public void SpeedLimitOfRouteExceeded_Fail()
    {
        Train train = CreateTrain();

        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(1000)),
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(1),
            integrator: new Integrator());

        SimulationResult r = route.Run(train);

        Assert.False(r.Success);
        Assert.Equal(FailReason.SpeedLimitExceeded, r.Reason);
    }

    [Fact]
    public void PowerRoadThenRoadAndStation_Success()
    {
        Train train = CreateTrain();

        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(1000)),
                new Road(new Distance(10)),
                new Station(new Speed(20000), new Time(10)),
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(10000),
            integrator: new Integrator());

        SimulationResult r = route.Run(train);

        Assert.True(r.Success);
    }

    [Fact]
    public void SpeedLimitOfStationExceeded_Fail()
    {
        Train train = CreateTrain();

        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(10000)),
                new Station(new Speed(2), new Time(10)),
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(10000),
            integrator: new Integrator());

        SimulationResult r = route.Run(train);

        Assert.False(r.Success);
        Assert.Equal(FailReason.SpeedLimitExceeded, r.Reason);
    }

    [Fact]
    public void SpeedOnlyRouteLimitExceeded_Fail()
    {
        Train train = CreateTrain();

        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(10000)),
                new Road(new Distance(10)),
                new Station(new Speed(2000), new Time(10)),
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(1),
            integrator: new Integrator());

        SimulationResult r = route.Run(train);

        Assert.False(r.Success);
        Assert.Equal(FailReason.SpeedLimitExceeded, r.Reason);
    }

    [Fact]
    public void SpeedLimitExceededOnlyOnRoads_Success()
    {
        Train train = CreateTrain(initialSpeed: 1);

        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(100), new Force(1000)),
                new Road(new Distance(1)),
                new PowerRoad(new Distance(100), new Force(-1000)),
                new Station(new Speed(40), new Time(10)),
                new Road(new Distance(1)),
                new PowerRoad(new Distance(100), new Force(1000)),
                new Road(new Distance(1)),
                new PowerRoad(new Distance(100), new Force(-1000)),
            },
            endSpeedLimit: new Speed(40),
            integrator: new Integrator());

        SimulationResult r = route.Run(train);

        Assert.True(r.Success);
    }

    [Fact]
    public void SimpleRoadWithZeroSpeed_Fail()
    {
        Train train = CreateTrain();

        var route = new Route(
            new IRouteSegment[]
            {
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(20),
            integrator: new Integrator());

        SimulationResult r = route.Run(train);

        Assert.False(r.Success);
        Assert.Equal(FailReason.NoProgress, r.Reason);
    }

    [Fact]
    public void TwoRoadsWithDifferentForces_Fail()
    {
        Train train = CreateTrain(massKg: 1000, maxForce: 10000, dtSec: 0.1);

        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(100)),
                new PowerRoad(new Distance(10), new Force(-200)),
            },
            endSpeedLimit: new Speed(20),
            integrator: new Integrator());

        SimulationResult r = route.Run(train);

        Assert.False(r.Success);
    }
}
