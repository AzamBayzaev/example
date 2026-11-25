using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Application.Users.Repositories;
using BazzarOn.Mediator.Helper.Commands;
using BazzarOn.Mediator.Helper.Exceptions;
using FluentValidation;

namespace BazzarOn.Application.Users.Commands;

public record DeleteUserCommand(Guid UserId, string Password) : ICommand<string>;

// ReSharper disable once UnusedType.Global
public class DeleteUserValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("The id cannot be empty");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("The password cannot be empty");
    }
}

public class DeleteUserCommandHandler : ICommandHandler<DeleteUserCommand, string>
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;

    public DeleteUserCommandHandler(
        IUserRepository userRepository,
        IIdentityService identityService)
    {
        _userRepository = userRepository;
        _identityService = identityService;
    }

    public async Task<string> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken)
                   ?? throw new ResourceNotFoundException(UserErrors.UserIdNotFound);

        if (!await _identityService.CheckPasswordAsync(request.UserId, request.Password, cancellationToken))
            throw new BusinessLogicException(UserErrors.InvalidCredentials);

        user.Delete();
        await _userRepository.SaveChangesAsync(cancellationToken);

        return "User deleted successfully";
    }
}