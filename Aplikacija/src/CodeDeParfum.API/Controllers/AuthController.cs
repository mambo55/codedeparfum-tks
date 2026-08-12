using CodeDeParfum.Application.Features.Auth.Commands.RegisterUser;
using CodeDeParfum.Application.Features.Auth.Queries.LoginUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CodeDeParfum.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
    {
        var isSuccess = await _sender.Send(command);
        if (isSuccess)
        {
            return Ok(new { message = "Uspešna registracija!" });
        }
        return BadRequest(new { message = "Registracija nije uspela. Proverite podatke." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserQuery query)
    {
        try
        {
            var token = await _sender.Send(query);
            return Ok(new { token = token });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}