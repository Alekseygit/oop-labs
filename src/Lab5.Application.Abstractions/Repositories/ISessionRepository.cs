using Lab5.Domain.Sessions;

namespace Lab5.Application.Abstractions.Repositories;

public interface ISessionRepository
{
    void Add(WorkSession workSession);

    WorkSession TryGetSessionById(Guid sessionId);
}