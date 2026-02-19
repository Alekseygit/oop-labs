using Lab5.Application.Services;
using Lab5.Presentation.Http.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab5.Presentation.Http.Controllers;

[ApiController]
[Route("session")]
public class SessionController : ControllerBase
{
    private readonly SessionService _sessionService;

    public SessionController(SessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("create-user-session")]
    public ActionResult<Guid> CreateUserSession([FromBody] CreateUserSessionRequest request)
    {
        try
        {
            Guid sessionKey = _sessionService.CreateUserSession(request.AccountId, request.Pin);
            return Ok(sessionKey);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("create-admin-session")]
    public ActionResult<Guid> CreateAdminSession([FromBody] CreateAdminSessionRequest request)
    {
        try
        {
            Guid sessionKey = _sessionService.CreateAdminSession(request.SystemPassword);
            return Ok(sessionKey);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}