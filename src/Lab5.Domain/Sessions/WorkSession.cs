namespace Lab5.Domain.Sessions;

public abstract class WorkSession
{
    public Guid Id { get; } = Guid.NewGuid();

    public WorkSessionState State { get; set; }
}