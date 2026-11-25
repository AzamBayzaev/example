using BazzarOn.Application.Users.Models;

namespace BazzarOn.Application.Users.Interfaces;

public interface IIdentityService
{
    Task CreateUserAsync(
        Guid userId,
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    Task<Guid?> GetUserIdByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<CredentialsCheckResult> CheckCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<bool> CheckPasswordAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken = default);

    Task ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default);
    
    Task HardDeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);
}