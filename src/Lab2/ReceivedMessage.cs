namespace Itmo.ObjectOrientedProgramming.Lab2;

public enum MessageStatus
{
    Read,
    Unread,
}

public class ReceivedMessage
{
    public ReceivedMessage(Message message)
    {
        Message = message;
        Status = MessageStatus.Unread;
    }

    public Message Message { get; }

    public MessageStatus Status { get; private set; }

    public void Read()
    {
        if (Status != MessageStatus.Read)
        {
            Status = MessageStatus.Read;
        }
        else
        {
            throw new InvalidOperationException("MessageIsAlreadyRead");
        }
    }
}