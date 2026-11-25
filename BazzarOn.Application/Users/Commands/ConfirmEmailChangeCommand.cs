using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Mediator.Helper.Commands;

namespace BazzarOn.Application.Users.Commands;

public record ConfirmEmailChangeCommand(Guid UserId, string NewEmail, string Code) : ICommand<string>;

public class ConfirmEmailChangeCommandHandler : ICommandHandler<ConfirmEmailChangeCommand, string>
{
    private readonly IEmailVerificationService _emailVerificationService;

    public ConfirmEmailChangeCommandHandler(IEmailVerificationService emailVerificationService)
        => _emailVerificationService = emailVerificationService;

    public async Task<string> Handle(ConfirmEmailChangeCommand request, CancellationToken cancellationToken)
    {
        var ok = await _emailVerificationService.ConfirmEmailChangeAsync(
            request.UserId, request.NewEmail, request.Code, cancellationToken);

        return ok ? "Email changed successfully" : "Email change failed";
    }
}