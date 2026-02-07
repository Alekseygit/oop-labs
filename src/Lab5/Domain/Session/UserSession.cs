namespace Lab5.Domain.Session;

public class UserSession : Session
{
    public Guid AccountId { get; }

    public UserSession(Guid accountId)
    {
        AccountId = accountId;
    }
}