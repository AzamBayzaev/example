namespace BazzarOn.Application.Users.Models;

public enum CredentialsStatus
{
    Success,
    InvalidCredentials,
    EmailNotConfirmed,
    LockedOut
}

public sealed record CredentialsCheckResult(CredentialsStatus Status, Guid? UserId = null);