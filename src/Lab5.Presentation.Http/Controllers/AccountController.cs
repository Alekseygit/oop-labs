using Lab5.Application.Abstractions;
using Lab5.Application.Contracts.Models;
using Lab5.Application.Services;
using Lab5.Domain;
using Lab5.Domain.Operations;
using Lab5.Presentation.Http.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab5.Presentation.Http.Controllers;

[ApiController]
[Route("account")]
public class AccountController : ControllerBase
{
    private readonly AccountService _accountService;

    public AccountController(IPersistenceContext context)
    {
        _accountService = new AccountService(context);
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
    public ActionResult<BankAccountDto> Deposit([FromBody] DepositRequest request)
    {
        try
        {
            _accountService.Deposit(request.AccountId, request.Amount);
            BankAccount account = _accountService.GetAccount(request.AccountId);
            return Ok(new BankAccountDto(account.Balance, account.Id));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("history")]
    public ActionResult<HistoryDto> GetHistory([FromQuery] Guid sessionKey)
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
