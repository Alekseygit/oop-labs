namespace Lab5.Application.Contracts.Services;

public interface ISessionService
{
    Guid CreateAdminSession(string systemPassword);

    Guid CreateUserSession(Guid accountId, string pin);
}