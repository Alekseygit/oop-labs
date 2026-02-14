using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Contracts;
using Lab5.Application.Services;
using Lab5.Domain.Operations;
using Microsoft.AspNetCore.Mvc;

namespace Lab5.Presentation.Http.Controllers;

[ApiController]
[Route("account")]
public class AccountController : ControllerBase
{
    private readonly AccountService _accountService;

    public AccountController(IBankAccountsRepository accountRepository, IHistoryRepository historyRepository)
    {
        _accountService = new AccountService(accountRepository, historyRepository);
    }

    [HttpPost("create")]
    public IActionResult CreateAccount([FromBody] CreateAccountRequest request)
    {
        try
        {
            _accountService.CreateAccount(
                request.SessionKey,
                request.Pin);

            return Ok("Account created");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("balance")]
    public ActionResult<int> GetBalance([FromBody] Guid sessionKey)
    {
        try
        {
            int balance = _accountService.GetBalance(sessionKey);
            return Ok(balance);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("withdraw")]
    public IActionResult Withdraw([FromBody] WithdrawRequest request)
    {
        try
        {
            return _accountService.Withdraw(request.SessionKey, request.Amount) is OperationResult.Fail
                ? BadRequest("not enough money")
                : Ok("Withdraw success");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("deposit")]
    public IActionResult Deposit([FromBody] DepositRequest request)
    {
        try
        {
            _accountService.Deposit(request.SessionKey, request.Amount);
            return Ok("Deposit success");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("history")]
    public ActionResult<IReadOnlyCollection<IOperation>> GetHistory([FromQuery] Guid sessionKey)
    {
        try
        {
            ICollection<IOperation> operations = _accountService.GetHistory(sessionKey);

            return Ok(operations);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
