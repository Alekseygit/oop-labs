using Lab5.Application.Abstractions;
using Lab5.Application.Contracts.Services;
using Lab5.Domain;
using Lab5.Domain.Sessions;

namespace Lab5.Application.Services;

public class SessionService : ISessionService
{
    private readonly string _password;
    private readonly IPersistenceContext _context;

    public SessionService(IPersistenceContext context, string password)
    {
        _context = context;
        _password = password;
    }

    public Guid CreateAdminSession(string systemPassword)
    {
        if (systemPassword != _password)
            throw new UnauthorizedAccessException("wrong system password");

        var session = new AdminWorkSession();
        _context.Sessions.Add(session);

        return session.Id;
    }

    public Guid CreateUserSession(Guid accountId, string pin)
    {
        BankAccount? account = _context.Accounts.TryGetAccountById(accountId);
        if (account is null)
            throw new ArgumentException("account not found");

        if (account.Pin != pin)
            throw new UnauthorizedAccessException("wrong pin");

        var session = new UserWorkSession(accountId);
        _context.Sessions.Add(session);

        return session.Id;
    }
}