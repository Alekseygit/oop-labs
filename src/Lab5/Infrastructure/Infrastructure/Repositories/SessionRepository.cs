using Lab5.Application.Abstractions.Repositories;
using Lab5.Domain.Session;

namespace Lab5.Infrastructure.Infrastructure.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, Session> _values = [];

    public void Add(Session session)
    {
        _values.Add(session.Id, session);
    }

    public Session TryGetSessionById(Guid sessionId)
    {
        return _values[sessionId];
    }
}