using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Application.Users.Repositories;
using BazzarOn.Application.Users.Specifications;
using BazzarOn.Domain.Enum;
using BazzarOn.Domain.ValueObjects;
using BazzarOn.Mediator.Helper.Commands;
using BazzarOn.Mediator.Helper.Exceptions;
using FluentValidation;

namespace BazzarOn.Application.Users.Commands;

public record UpdateUserCommand(
    Guid UserId,
    string? Username,
    string? Email,
    UserRole? Role,
    string? CurrentPassword,
    string? NewPassword) : ICommand<string>;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(c => c)
            .Must(c => c.Username is not null || c.Email is not null
                       || c.Role is not null || c.NewPassword is not null)
            .WithMessage("Nothing to update");

        RuleFor(c => c.Username!)
            .NotEmpty().MaximumLength(30)
            .When(c => c.Username is not null);

        RuleFor(c => c.Email!)
            .NotEmpty().EmailAddress().MaximumLength(50)
            .When(c => c.Email is not null);

        RuleFor(c => c.Role)
            .IsInEnum().WithMessage("Invalid role")
            .Must(r => SelectableRoles.IsAllowed(r!.Value)).WithMessage("This role cannot be selected")
            .When(c => c.Role is not null);

        RuleFor(c => c.NewPassword!)
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .Matches("[0-9]").WithMessage("Password must contain a digit")
            .MaximumLength(40)
            .NotEqual(c => c.CurrentPassword).WithMessage("New password must differ from the current one")
            .When(c => c.NewPassword is not null);

        RuleFor(c => c.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required to change email or password")
            .When(c => c.Email is not null || c.NewPassword is not null);
    }
}

public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, string>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(
        IUserRepository userRepository,
        IIdentityService identityService,
        IEmailVerificationService emailVerificationService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _identityService = identityService;
        _emailVerificationService = emailVerificationService;
        _unitOfWork = unitOfWork;
    }

    public async Task<string> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new ResourceNotFoundException(UserErrors.UserNotFound);

        var usernameChanged = request.Username is not null && request.Username != user.Username.Value;
        var roleChanged = request.Role is not null && request.Role != user.UserRole;
        var emailChange = request.Email is not null;
        var passwordChange = request.NewPassword is not null;

        if (roleChanged && user.UserRole == UserRole.Admin)
            throw new BusinessLogicException(UserErrors.RoleChangeNotAllowed);

        if (emailChange || passwordChange)
        {
            if (!await _identityService.CheckPasswordAsync(request.UserId, request.CurrentPassword!, cancellationToken))
                throw new BusinessLogicException(UserErrors.InvalidCredentials);
        }

        if (usernameChanged && await _userRepository.AnyAsync(new ByUserNameSpec(request.Username!), cancellationToken))
            throw new BusinessLogicException(UserErrors.UserAlreadyExists);

        if (emailChange && await _identityService.EmailExistsAsync(request.Email!, cancellationToken))
            throw new BusinessLogicException(UserErrors.EmailAlreadyExists);

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            if (usernameChanged || roleChanged)
            {
                if (usernameChanged)
                    user.UpdateProfile(new Username(request.Username!));

                if (roleChanged)
                    user.ChangeRole(request.Role!.Value);

                await _userRepository.SaveChangesAsync(cancellationToken);
            }

            if (passwordChange)
            {
                await _identityService.ChangePasswordAsync(
                    request.UserId, request.CurrentPassword!, request.NewPassword!, cancellationToken);
            }

            return true;
        }, cancellationToken);

        if (emailChange)
        {
            await _emailVerificationService.SendEmailChangeCodeAsync(
                request.UserId, request.Email!, cancellationToken);

            return "Profile updated. Confirm the new email with the code we sent to it";
        }

        return "Profile updated successfully";
    }
}