using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Destinations;
using Itmo.ObjectOrientedProgramming.Lab2.Formatters.InnerFormatters;
using Itmo.ObjectOrientedProgramming.Lab2.Loggers;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class MessageSystemTests
{
    [Fact]
    public void UserReceivesMessage_MessageStoredAsUnread_Success()
    {
        // Arrange
        var user = new User("Aleksey");
        var message = new Message("Header", "Body", Importance.Default);

        // Act
        user.ReceiveMessage(message);

        // Assert
        Assert.Single(user.GetMessages());
        Assert.Same(message, user.GetMessages()[0].Message);
        Assert.Equal(MessageStatus.Unread, user.GetMessages()[0].Status);
    }

    [Fact]
    public void MarkUnreadAsRead_StatusChangesToRead_Success()
    {
        // Arrange
        var user = new User("Aleksey");
        var message = new Message("Header", "Body", Importance.Default);
        user.ReceiveMessage(message);

        ReceivedMessage received = user.GetMessages()[0];
        Assert.Equal(MessageStatus.Unread, received.Status);

        // Act
        user.Read(received);

        // Assert
        Assert.Equal(MessageStatus.Read, received.Status);
    }

    [Fact]
    public void MarkReadAsRead_Fail()
    {
        // Arrange
        var user = new User("Aleksey");
        var message = new Message("Header", "Body", Importance.Default);
        user.ReceiveMessage(message);

        ReceivedMessage received = user.GetMessages()[0];

        // Act
        user.Read(received);

        // Assert
        Assert.Throws<InvalidOperationException>(() => user.Read(received));
        Assert.Equal(MessageStatus.Read, received.Status);
    }

    [Fact]
    public void FilterConfigured_MessageBelowThreshold_Success()
    {
        // Arrange
        var inner = new SpyDestination();
        var filtered = new FilteredDestination(inner, Importance.Primary);

        var lowImportanceMessage = new Message("Promo", "Body", Importance.Default);

        // Act
        filtered.ReceiveMessage(lowImportanceMessage);

        // Assert
        Assert.Equal(0, inner.CallCount);
    }

    [Fact]
    public void LoggerCalled_Success()
    {
        // Arrange
        var inner = new SpyDestination();
        var logger = new SpyLogger();

        var loggingDestination = new LoggerDestination(inner, logger);
        var message = new Message("Header", "Body", Importance.Default);

        // Act
        loggingDestination.ReceiveMessage(message);

        // Assert
        Assert.Equal(1, logger.CallCount);
    }

    [Fact]
    public void FormattingArchiver_Success()
    {
        // Arrange
        var message = new Message("Header", "Body", Importance.Primary);

        var archiver = new FormatterArchiver(new MarkdownFormatter());

        // Act
        archiver.Archive(message);

        // Assert
        Assert.Single(archiver.GetMessages());
        Assert.Equal("# Header/nBody/nImportance: Primary", archiver.GetMessages()[0]);
    }

    [Fact]
    public void TwoUserDestinations_OneWithFilter_Success()
    {
        // Arrange
        var user = new User("Aleksey");
        var filtered = new FilteredDestination(user, Importance.Primary);

        var topic = new Topic("news");
        topic.Add(user);
        topic.Add(filtered);

        var lowImportanceMessage = new Message("Header", "Body", Importance.Default);

        // Act
        topic.ReceiveMessage(lowImportanceMessage);

        // Assert
        Assert.Single(user.GetMessages());
        Assert.Equal(MessageStatus.Unread, user.GetMessages()[0].Status);
        Assert.Same(lowImportanceMessage, user.GetMessages()[0].Message);
    }

    private sealed class SpyDestination : IDestination
    {
        public int CallCount { get; private set; }

        public void ReceiveMessage(Message message)
        {
            CallCount++;
        }
    }

    private sealed class SpyLogger : ILogger
    {
        public int CallCount { get; private set; }

        public void Log(string text)
        {
            CallCount++;
        }
    }
}
