using BazzarOn.Application.Users.Interfaces;
using BazzarOn.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace BazzarOn.Infrastructure.Emailing;

public class EmailVerificationService : IEmailVerificationService
{
    private readonly UserManager<AppUserIdentity> _userManager;
    private readonly IEmailService _emailService;

    private static readonly string TokenProvider = TokenOptions.DefaultEmailProvider;
    private const string TokenPurpose = "EmailConfirmation";

    public EmailVerificationService(
        UserManager<AppUserIdentity> userManager,
        IEmailService emailService)
    {
        _userManager = userManager;
        _emailService = emailService;
    }

    public async Task SendConfirmationEmailAsync(Guid userId, CancellationToken cancellationToken)
    {
        var identityUser = await GetIdentityUserAsync(userId);

        if (identityUser.EmailConfirmed)
            return;

        var email = identityUser.Email
                    ?? throw new InvalidOperationException("Identity user has no email");

        var code = await _userManager.GenerateUserTokenAsync(identityUser, TokenProvider, TokenPurpose);

        var html = $@"
            <h2>Confirm email</h2>
            <p>Your code Confirmation:</p>
            <h1 style='font-size: 24px; letter-spacing: 4px;'>{code}</h1>";

        await _emailService.SendEmailAsync(email, "Code for Confirmation", html);
    }

    public async Task<bool> ConfirmEmailAsync(Guid userId, string code, CancellationToken cancellationToken)
    {
        var identityUser = await GetIdentityUserAsync(userId);

        if (identityUser.EmailConfirmed)
            return false;

        var isValid = await _userManager.VerifyUserTokenAsync(identityUser, TokenProvider, TokenPurpose, code);

        if (!isValid)
            return false;

        identityUser.EmailConfirmed = true;
        var result = await _userManager.UpdateAsync(identityUser);

        return result.Succeeded;
    }

    public Task ResendConfirmationEmailAsync(Guid userId, CancellationToken cancellationToken)
        => SendConfirmationEmailAsync(userId, cancellationToken);

    public async Task SendEmailChangeCodeAsync(Guid userId, string newEmail, CancellationToken cancellationToken)
    {
        var identityUser = await GetIdentityUserAsync(userId);
        var code = await _userManager.GenerateChangeEmailTokenAsync(identityUser, newEmail);

        var html = $@"
        <h2>Confirm new email</h2>
        <p>Your code:</p>
        <h1 style='font-size: 24px; letter-spacing: 4px;'>{code}</h1>";

        await _emailService.SendEmailAsync(newEmail, "Code for email change", html);
    }

    public async Task<bool> ConfirmEmailChangeAsync(Guid userId, string newEmail, string code, CancellationToken cancellationToken)
    {
        var identityUser = await GetIdentityUserAsync(userId);
        var result = await _userManager.ChangeEmailAsync(identityUser, newEmail, code);
        return result.Succeeded;
    }
    
    private async Task<AppUserIdentity> GetIdentityUserAsync(Guid userId)
    {
        var identityUser = await _userManager.FindByIdAsync(userId.ToString());
        return identityUser ?? throw new InvalidOperationException("Identity user not found");
    }
}