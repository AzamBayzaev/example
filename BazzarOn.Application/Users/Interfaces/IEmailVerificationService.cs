namespace BazzarOn.Application.Users.Interfaces;

public interface IEmailVerificationService
{
    Task SendConfirmationEmailAsync(Guid userId,CancellationToken cancellationToken);
    Task<bool> ConfirmEmailAsync(Guid userId, string token,CancellationToken cancellationToken);
    Task ResendConfirmationEmailAsync(Guid userId,CancellationToken cancellationToken);
    Task SendEmailChangeCodeAsync(Guid userId, string newEmail, CancellationToken cancellationToken);
    Task<bool> ConfirmEmailChangeAsync(Guid userId, string newEmail, string code, CancellationToken cancellationToken);
}