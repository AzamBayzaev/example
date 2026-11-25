using BazzarOn.Domain.Enum;

namespace BazzarOn.Api.Models;

public record UpdateMeRequest(
    string? Username,
    string? Email,
    UserRole? Role,
    string? CurrentPassword,
    string? NewPassword);