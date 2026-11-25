using BazzarOn.Domain.Enum;

namespace BazzarOn.Application.Users;

public static class SelectableRoles
{
    public static bool IsAllowed(UserRole role) => role is UserRole.User or UserRole.Seller;
}