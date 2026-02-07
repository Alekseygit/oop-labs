using Lab5.Domain.Session;

namespace Lab5.Application.Abstractions.Repositories;

public interface ISessionRepository
{
    void Add(Session session);

    Session TryGetSessionById(Guid sessionId);
}