using Itmo.ObjectOrientedProgramming.Lab4.Core;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class CommandTests
{
    [Fact]
    public void Connect_Success()
    {
        // Arrange
        string absolutePath = @"/Users/aleksey/Alekseygit";
        string command = $"connect {absolutePath} -m local";
        var parser = new Parser();

        // Act
        CommandResult result = parser.Parse(command);

        // Assert
        Assert.Equal(new CommandResult.Success(), result);
    }

    [Fact]
    public void Disconnect_Success()
    {
        // Arrange
        string command = "disconnect";
        var parser = new Parser();

        // Act
        CommandResult result = parser.Parse(command);

        // Assert
        Assert.Equal(new CommandResult.Success(),  result);
    }

    [Fact]
    public void TreeGotoWithoutConnect_Fail()
    {
        // Arrange
        string path = @"/home/user/documents";
        string command = $"tree goto {path}";
        var parser = new Parser();

        // Act
        CommandResult result = parser.Parse(command);

        // Assert
        Assert.Equal(new CommandResult.Fail("Not connected"), result);
    }

    [Fact]
    public void TreeGotoWithConnect_Success()
    {
        // Arrange
        string path = @"/home/user/documents";
        string absolutePath = @"/Users/aleksey/Alekseygit";
        string command1 = $"connect {absolutePath} -m local";
        string command2 = $"tree goto {path}";
        var parser = new Parser();

        // Act
        CommandResult result1 = parser.Parse(command1);
        CommandResult result2 = parser.Parse(command2);

        // Assert
        Assert.Equal(new CommandResult.Success(), result1);
        Assert.Equal(new CommandResult.Success(), result2);
    }

    [Fact]
    public void TreeListWithConnect_Success()
    {
        // Arrange
        string absolutePath = @"/Users/aleksey/Alekseygit";
        string command1 = $"connect {absolutePath} -m local";
        string command2 = "tree list -d 3";
        var parser = new Parser();

        // Act
        CommandResult result1 = parser.Parse(command1);
        CommandResult result2 = parser.Parse(command2);

        // Assert
        Assert.Equal(new CommandResult.Success(), result1);
        Assert.Equal(new CommandResult.Success(), result2);
    }

    [Fact]
    public void DisconnectAfterConnect_Success()
    {
        // Arrange
        string absolutePath = @"/Users/aleksey/Alekseygit";
        string command1 = $"connect {absolutePath} -m local";
        string command2 = "disconnect";
        var parser = new Parser();

        // Act
        CommandResult result1 = parser.Parse(command1);
        CommandResult result2 = parser.Parse(command2);

        // Assert
        Assert.Equal(new CommandResult.Success(), result1);
        Assert.Equal(new CommandResult.Success(), result2);
    }
}