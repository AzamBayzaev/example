using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Mediator.Helper.Commands;
using FluentValidation;

namespace BazzarOn.Application.Users.Commands;

public record ResendEmailVerificationCommand(string Email) : ICommand<(bool, string)>;

// ReSharper disable once UnusedType.Global
public class ResendEmailVerificationValidator : AbstractValidator<ResendEmailVerificationCommand>
{
    public ResendEmailVerificationValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email")
            .MaximumLength(50).WithMessage("Email cannot exceed 50 characters");
    }
}

public class ResendEmailVerificationCommandHandler : ICommandHandler<ResendEmailVerificationCommand, (bool, string)>
{
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IIdentityService _identityService;

    public ResendEmailVerificationCommandHandler(
        IEmailVerificationService emailVerificationService,
        IIdentityService identityService)
    {
        _emailVerificationService = emailVerificationService;
        _identityService = identityService;
    }

    public async Task<(bool, string)> Handle(
        ResendEmailVerificationCommand request,
        CancellationToken cancellationToken)
    {
        var userId = await _identityService.GetUserIdByEmailAsync(request.Email, cancellationToken);

        if (userId is not null)
            await _emailVerificationService.ResendConfirmationEmailAsync(userId.Value, cancellationToken);

        return (true, "If the email is registered and not yet confirmed, a new code has been sent");
    }
}