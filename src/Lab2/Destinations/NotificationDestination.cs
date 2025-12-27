using Itmo.ObjectOrientedProgramming.Lab2.NotificationSystems;

namespace Itmo.ObjectOrientedProgramming.Lab2.Destinations;

public class NotificationDestination : IDestination
{
    private readonly INotificationSystem _notificationSystem;
    private readonly IReadOnlyCollection<string> _keywords;

    public NotificationDestination(INotificationSystem system, IReadOnlyCollection<string> keywords)
    {
        _notificationSystem = system;
        _keywords = keywords;
    }

    public void ReceiveMessage(Message message)
    {
        foreach (string keyword in _keywords)
        {
            if (message.Header != keyword && message.Body != keyword) continue;
            _notificationSystem.Notify();
            return;
        }
    }
}