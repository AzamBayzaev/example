using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Application.Users.Models;
using BazzarOn.Application.Users.Repositories;
using BazzarOn.Mediator.Helper.Commands;
using BazzarOn.Mediator.Helper.Exceptions;
using FluentValidation;

namespace BazzarOn.Application.Users.Commands;

public record LoginUserCommand(string Email, string Password) : ICommand<string>;

// ReSharper disable once UnusedType.Global
public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(u => u.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is invalid")
            .MaximumLength(50).WithMessage("Email cannot exceed 50 characters");

        RuleFor(u => u.Password)
            .NotEmpty().WithMessage("Password is required")
            .MaximumLength(40).WithMessage("Password cannot exceed 40 characters");
    }
}

public class LoginUserCommandHandler : ICommandHandler<LoginUserCommand, string>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginUserCommandHandler(
        IUserRepository userRepository,
        IIdentityService identityService,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _identityService = identityService;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<string> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var check = await _identityService.CheckCredentialsAsync(
            request.Email, request.Password, cancellationToken);

        switch (check.Status)
        {
            case CredentialsStatus.EmailNotConfirmed:
                throw new BusinessLogicException(UserErrors.EmailNotConfirmed);
            case CredentialsStatus.LockedOut:
                throw new BusinessLogicException(UserErrors.AccountLocked);
            case not CredentialsStatus.Success:
                throw new BusinessLogicException(UserErrors.InvalidCredentials);
        }

        var user = await _userRepository.GetByIdAsync(check.UserId!.Value, cancellationToken);

        if (user is null)
            throw new BusinessLogicException(UserErrors.InvalidCredentials);

        return _jwtTokenGenerator.Generate(user.Id, user.UserRole);
    }
}