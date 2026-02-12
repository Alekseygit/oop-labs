namespace Lab5.Domain.Sessions;

public class UserWorkSession : WorkSession
{
    public Guid AccountId { get; }

    public UserWorkSession(Guid accountId)
    {
        AccountId = accountId;
    }
}