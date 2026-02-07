namespace Lab5.Domain.Session;

public abstract class Session
{
    public Guid Id { get; } = Guid.NewGuid();

    public SessionState State { get; set; }
}