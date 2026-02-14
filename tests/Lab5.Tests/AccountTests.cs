using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Services;
using Lab5.Domain.Operations;
using Lab5.Domain.Sessions;
using Lab5.Infrastructure.Repositories;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class AccountTests
{
    private readonly IBankAccountsRepository _accountsRepository;
    private readonly AccountService _accountService;
    private readonly IHistoryRepository _historyRepository;

    public AccountTests()
    {
        _accountsRepository = new BankAccountRepository();
        _historyRepository = new HistoryRepository();
        _accountService = new AccountService(_accountsRepository, _historyRepository);
    }

    [Fact]
    public void Deposit_Success()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();

        var userSession = new UserWorkSession(sessionKey);
        Guid accountId = _accountService.CreateAccount(sessionKey, "123456");

        // Act
        _accountService.Deposit(accountId, 500);

        // Assert
        Assert.Equal(500, _accountService.GetBalance(accountId));
    }

    [Fact]
    public void Withdraw_Success()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();

        var userSession = new UserWorkSession(sessionKey);
        Guid accountId = _accountService.CreateAccount(sessionKey, "123456");

        // Act
        _accountService.Deposit(accountId, 500);
        _accountService.Withdraw(accountId, 300);

        // Assert
        Assert.Equal(200, _accountService.GetBalance(accountId));
    }

    [Fact]
    public void Withdraw_Fail()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();

        var userSession = new UserWorkSession(sessionKey);
        Guid accountId = _accountService.CreateAccount(sessionKey, "123456");

        // Act
        _accountService.Deposit(accountId, 200);
        OperationResult result = _accountService.Withdraw(accountId, 300);

        // Assert
        Assert.True(result is OperationResult.Fail);
    }

    [Fact]
    public void WithdrawToZero_Success()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();

        var userSession = new UserWorkSession(sessionKey);
        Guid accountId = _accountService.CreateAccount(sessionKey, "123456");

        // Act
        _accountService.Deposit(accountId, 500);
        _accountService.Withdraw(accountId, 500);

        // Assert
        Assert.Equal(0, _accountService.GetBalance(accountId));
    }
}