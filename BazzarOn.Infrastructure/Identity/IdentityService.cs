using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Application.Users.Models;
using BazzarOn.Mediator.Helper.Common.Models;
using BazzarOn.Mediator.Helper.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace BazzarOn.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<AppUserIdentity> _userManager;
    private readonly SignInManager<AppUserIdentity> _signInManager;
    public IdentityService(UserManager<AppUserIdentity> userManager, SignInManager<AppUserIdentity> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task CreateUserAsync(
        Guid userId,
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var identityUser = new AppUserIdentity
        {
            Id = userId,
            UserName = userId.ToString(),
            Email = email
        };

        var result = await _userManager.CreateAsync(identityUser, password);

        if (!result.Succeeded)
        {
            var errorMessages = string.Join(", ", result.Errors.Select(e => e.Description));
            var error = new Error("Identity.CreationFailed", errorMessages);
            throw new BusinessLogicException(error);
        }
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => await _userManager.FindByEmailAsync(email) is not null;

    public async Task<Guid?> GetUserIdByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user?.Id;
    }
    
    public async Task<CredentialsCheckResult> CheckCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return new CredentialsCheckResult(CredentialsStatus.InvalidCredentials);

        var result = await _signInManager.CheckPasswordSignInAsync(
            user, password, lockoutOnFailure: true);

        if (result.Succeeded)
            return new CredentialsCheckResult(CredentialsStatus.Success, user.Id);

        if (result.IsLockedOut)
            return new CredentialsCheckResult(CredentialsStatus.LockedOut);

        if (result.IsNotAllowed)
            return new CredentialsCheckResult(CredentialsStatus.EmailNotConfirmed);

        return new CredentialsCheckResult(CredentialsStatus.InvalidCredentials);
    }
    
    public async Task<bool> CheckPasswordAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user is not null && await _userManager.CheckPasswordAsync(user, password);
    }

    public async Task ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
                   ?? throw new ResourceNotFoundException(new Error("User.NotFound", "User not found"));

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

        if (!result.Succeeded)
        {
            var messages = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BusinessLogicException(new Error("Identity.PasswordChangeFailed", messages));
        }
    }
    
    public async Task HardDeleteUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return;

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            var messages = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new BusinessLogicException(new Error("Identity.DeleteFailed", messages));
        }
    }
}