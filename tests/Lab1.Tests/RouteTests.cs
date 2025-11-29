using Itmo.ObjectOrientedProgramming.Lab1.Physics;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Itmo.ObjectOrientedProgramming.Lab1.SimulationResults;
using Xunit;
using static System.Math;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class RouteTests
{
    [Fact]
    public void PowerRoadThenRoad_Success()
    {
        // Arrange
        Train train = CreateTrain();

        // Act
        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(1000)),
                new Road(new Distance(20)),
            },
            endSpeedLimit: new Speed(100));

        RouteRunResult result = route.Run(train);

        // Assert
        RouteRunResult.Success success = Assert.IsType<RouteRunResult.Success>(result);
    }

    [Fact]
    public void SpeedLimitOfRouteExceeded_Fail()
    {
        // Arrange
        Train train = CreateTrain();

        // Act
        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(1000)),
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(1));

        RouteRunResult result = route.Run(train);

        // Assert
        RouteRunResult.Fail fail = Assert.IsType<RouteRunResult.Fail>(result);
        Assert.Equal(FailReason.SpeedLimitExceeded, fail.Reason);
    }

    [Fact]
    public void PowerRoadThenRoadAndStation_Success()
    {
        // Arrange
        Train train = CreateTrain();

        // Act
        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(1000)),
                new Road(new Distance(10)),
                new Station(new Speed(20000), new Time(10)),
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(10000));

        RouteRunResult result = route.Run(train);

        // Assert
        RouteRunResult.Success success = Assert.IsType<RouteRunResult.Success>(result);
    }

    [Fact]
    public void SpeedLimitOfStationExceeded_Fail()
    {
        // Arrange
        Train train = CreateTrain();

        // Act
        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(10000)),
                new Station(new Speed(2), new Time(10)),
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(10000));

        RouteRunResult result = route.Run(train);

        // Assert
        RouteRunResult.Fail fail = Assert.IsType<RouteRunResult.Fail>(result);
        Assert.Equal(FailReason.SpeedLimitExceeded, fail.Reason);
    }

    [Fact]
    public void SpeedOnlyRouteLimitExceeded_Fail()
    {
        // Arrange
        Train train = CreateTrain();

        // Act
        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(10000)),
                new Road(new Distance(10)),
                new Station(new Speed(2000), new Time(10)),
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(1));

        RouteRunResult result = route.Run(train);

        // Assert
        RouteRunResult.Fail fail = Assert.IsType<RouteRunResult.Fail>(result);
        Assert.Equal(FailReason.SpeedLimitExceeded, fail.Reason);
    }

    [Fact]
    public void SpeedLimitExceededOnlyOnRoads_Success()
    {
        // Arrange
        Train train = CreateTrain(initialSpeed: 1);

        // Act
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
            endSpeedLimit: new Speed(40));

        RouteRunResult result = route.Run(train);

        // Assert
        RouteRunResult.Success success = Assert.IsType<RouteRunResult.Success>(result);
    }

    [Fact]
    public void SimpleRoadWithZeroSpeed_Fail()
    {
        // Arrange
        Train train = CreateTrain();

        // Act
        var route = new Route(
            new IRouteSegment[]
            {
                new Road(new Distance(10)),
            },
            endSpeedLimit: new Speed(20));

        RouteRunResult result = route.Run(train);

        // Assert
        RouteRunResult.Fail fail = Assert.IsType<RouteRunResult.Fail>(result);
        Assert.Equal(FailReason.NoProgress, fail.Reason);
    }

    [Fact]
    public void TwoRoadsWithDifferentForces_Fail()
    {
        // Arrange
        Train train = CreateTrain(massKg: 1000, maxForce: 10000, dtSec: 0.1);

        // Act
        var route = new Route(
            new IRouteSegment[]
            {
                new PowerRoad(new Distance(10), new Force(100)),
                new PowerRoad(new Distance(10), new Force(-200)),
            },
            endSpeedLimit: new Speed(20));

        RouteRunResult result = route.Run(train);

        // Assert
        RouteRunResult.Fail fail = Assert.IsType<RouteRunResult.Fail>(result);
    }

    private static Train CreateTrain(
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
}
