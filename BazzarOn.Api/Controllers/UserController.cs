using BazzarOn.Api.Extensions;
using BazzarOn.Api.Models;
using BazzarOn.Application.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BazzarOn.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IMediator mediator) : ControllerBase
{

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return Ok(result);
    }

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail(ConfirmEmailCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);

        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message, token = result.Token });
    }

    [HttpPost("resend-confirmation-email")]
    public async Task<IActionResult> ResendConfirmationEmail([FromBody] ResendEmailVerificationCommand request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken);
        return Ok(result);
    }
    
    [Authorize]
    [HttpPatch("me")]
    public async Task<IActionResult> UpdateMe(UpdateMeRequest body, CancellationToken ct)
    {
        var message = await mediator.Send(new UpdateUserCommand(
            User.GetUserId(), body.Username, body.Email, body.Role,
            body.CurrentPassword, body.NewPassword), ct);
        
        return Ok(new { message });
    }
    
    [Authorize]
    [HttpPost("me/confirm-email-change")]
    public async Task<IActionResult> ConfirmEmailChange(ConfirmEmailChangeRequest body, CancellationToken ct)
    {
        var message = await mediator.Send(
            new ConfirmEmailChangeCommand(User.GetUserId(), body.NewEmail, body.Code), ct);

        return Ok(new { message });
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand request, CancellationToken ct)
    {
        var token = await mediator.Send(request, ct);
        return Ok(new { token });
    }

    [Authorize]
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMe(DeleteMeRequest body, CancellationToken ct)
    {
        var message = await mediator.Send(new DeleteUserCommand(User.GetUserId(), body.Password), ct);
        return Ok(new { message });
    }
}