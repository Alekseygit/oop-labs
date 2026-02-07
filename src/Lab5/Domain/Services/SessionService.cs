using Lab5.Application.Abstractions.Repositories;
using Lab5.Domain.Sessions;
using Lab5.Infrastructure.Infrastructure.Repositories;

namespace Lab5.Domain.Services;

public class SessionService
{
    private readonly string _password;
    private readonly ISessionRepository _sessionRepository;
    private readonly IBankAccountsRepository _accountRepository;

    public SessionService(string password)
    {
        _sessionRepository = new SessionRepository();
        _accountRepository = new BankAccountRepository();
        _password = password;
    }

    public SessionService(ISessionRepository sessionRepository,  IBankAccountsRepository accountRepository, string password)
    {
        _sessionRepository = sessionRepository;
        _accountRepository = accountRepository;
        _password = password;
    }

    public Guid CreateAdminSession(string systemPassword)
    {
        if (systemPassword != _password)
            throw new UnauthorizedAccessException("wrong system password");

        var session = new AdminWorkSession();
        _sessionRepository.Add(session);

        return session.Id;
    }

    public Guid CreateUserSession(Guid accountId, string pin)
    {
        BankAccount? account = _accountRepository.TryGetAccountById(accountId);
        if (account is null)
            throw new ArgumentException("account not found");

        if (account.Pin != pin)
            throw new UnauthorizedAccessException("wrong pin");

        var session = new UserWorkSession(accountId);
        _sessionRepository.Add(session);

        return session.Id;
    }
}