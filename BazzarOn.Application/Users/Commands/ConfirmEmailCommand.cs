using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Application.Users.Repositories;
using BazzarOn.Mediator.Helper.Commands;
using FluentValidation;

namespace BazzarOn.Application.Users.Commands;

public record ConfirmEmailResult(bool Success, string Message, string? Token = null);

public record ConfirmEmailCommand(string Email, string Code) : ICommand<ConfirmEmailResult>;

// ReSharper disable once UnusedType.Global
public class ConfirmEmailValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email")
            .MaximumLength(50).WithMessage("Email cannot exceed 50 characters");

        RuleFor(c => c.Code)
            .NotEmpty().WithMessage("Code is required")
            .MaximumLength(10).WithMessage("Code cannot exceed 10 characters");
    }
}
public class ConfirmEmailCommandHandler : ICommandHandler<ConfirmEmailCommand, ConfirmEmailResult>
{
    private const string FailMessage = "Email verification failed";

    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IIdentityService _identityService;
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public ConfirmEmailCommandHandler(
        IEmailVerificationService emailVerificationService,
        IIdentityService identityService,
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _emailVerificationService = emailVerificationService;
        _identityService = identityService;
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<ConfirmEmailResult> Handle(
        ConfirmEmailCommand request,
        CancellationToken cancellationToken)
    {
        var userId = await _identityService.GetUserIdByEmailAsync(request.Email, cancellationToken);
        if (userId is null)
            return new ConfirmEmailResult(false, FailMessage);

        var confirmed = await _emailVerificationService.ConfirmEmailAsync(
            userId.Value, request.Code, cancellationToken);
        if (!confirmed)
            return new ConfirmEmailResult(false, FailMessage);

        var user = await _userRepository.GetByIdAsync(userId.Value, cancellationToken);
        if (user is null)
            return new ConfirmEmailResult(false, FailMessage);

        var token = _jwtTokenGenerator.Generate(user.Id, user.UserRole);

        return new ConfirmEmailResult(true, "Email verification succeeded", token);
    }
}