using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Application.Users.Models;
using BazzarOn.Application.Users.Repositories;
using BazzarOn.Application.Users.Specifications;
using BazzarOn.Domain.Enum;
using BazzarOn.Domain.ValueObjects;
using BazzarOn.Mediator.Helper.Commands;
using BazzarOn.Mediator.Helper.Exceptions;
using FluentValidation;

namespace BazzarOn.Application.Users.Commands;

public record RegisterUserCommand(
    string Username,
    string Email,
    string Password,
    UserRole Role
) : ICommand<(string, UserDto)>;

// ReSharper disable once UnusedType.Global
public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator()
    {
        RuleFor(u => u.Username)
            .NotEmpty().WithMessage("Username is required")
            .MaximumLength(30).WithMessage("Username cannot exceed 30 characters");

        RuleFor(u => u.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is invalid")
            .MaximumLength(50).WithMessage("Email cannot exceed 50 characters");

        RuleFor(u => u.Password)
            .NotEmpty().WithMessage("Password is required")
            .MaximumLength(40).WithMessage("Password cannot exceed 40 characters");
        
        RuleFor(u => u.Role)
            .IsInEnum().WithMessage("Invalid role")
            .Must(SelectableRoles.IsAllowed).WithMessage("This role cannot be selected");
    }
}

public class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, (string, UserDto)>
{
    private readonly IUserRepository _userRepository;
    private readonly UserMapper _userMapper;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        UserMapper userMapper,
        IEmailVerificationService emailVerificationService,
        IIdentityService identityService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _userMapper = userMapper;
        _emailVerificationService = emailVerificationService;
        _identityService = identityService;
        _unitOfWork = unitOfWork;
    }

    public async Task<(string, UserDto)> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var nameSpec = new ByUserNameSpec(command.Username);

        if (await _userRepository.AnyAsync(nameSpec, cancellationToken))
            throw new BusinessLogicException(UserErrors.UserAlreadyExists);

        if (await _identityService.EmailExistsAsync(command.Email, cancellationToken))
            throw new BusinessLogicException(UserErrors.EmailAlreadyExists);

        var userId = Guid.NewGuid();

        var newUser = await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _identityService.CreateUserAsync(
                userId,
                command.Email,
                command.Password,
                cancellationToken);

            var user = new Domain.Entities.User(userId, new Username(command.Username), command.Role);

            await _userRepository.AddAsync(user, cancellationToken);
            await _userRepository.SaveChangesAsync(cancellationToken);

            return user;
        }, cancellationToken);

        await _emailVerificationService.SendConfirmationEmailAsync(newUser.Id, cancellationToken);

        var userDto = _userMapper.Map(newUser);
        return ("User registered successfully", userDto);
    }
}