using Lab5.Application.Abstractions.Repositories;
using Lab5.Domain.Sessions;

namespace Lab5.Infrastructure.Infrastructure.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, WorkSession> _values = [];

    public void Add(WorkSession workSession)
    {
        _values.Add(workSession.Id, workSession);
    }

    public WorkSession TryGetSessionById(Guid sessionId)
    {
        return _values[sessionId];
    }
}