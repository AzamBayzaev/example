using BazzarOn.Domain.Enum;

namespace BazzarOn.Application.Users.Interfaces;

public interface IJwtTokenGenerator
{
    string Generate(Guid userId, UserRole role);
}