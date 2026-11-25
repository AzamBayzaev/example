using BazzarOn.Domain.Enum;
using BazzarOn.Domain.ValueObjects;

namespace BazzarOn.Application.Users.Models;

public record UserDto(
    Guid Id,
    string Username,
    UserRole UserRole,
    DateTime CreatedAt
);