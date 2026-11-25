using BazzarOn.Mediator.Helper.Common.Models;

namespace BazzarOn.Application.Users;

public static class UserErrors
{
    public static readonly Error UserAlreadyExists = new(
        "User.UserAlreadyExists",
        "User with this username already exists.");

    public static readonly Error EmailAlreadyExists = new(
        "User.EmailAlreadyExists",
        "User with this email already exists.");

    public static readonly Error UserNotFound = new(
        "User.NotFound",
        "User with this username does not exist.");

    public static readonly Error InvalidCredentials =
        new("User.InvalidCredentials", "Invalid email or password");

    public static readonly Error EmailNotConfirmed =
        new("User.EmailNotConfirmed", "Email is not confirmed");

    public static readonly Error AccountLocked =
        new("User.AccountLocked", "Account is temporarily locked. Try again later");

    public static readonly Error RoleChangeNotAllowed =
        new("User.RoleChangeNotAllowed", "Role cannot be changed this way");

    public static readonly Error UserIdNotFound = new(
        "User.UserIdNotFound",
        "User with this id does not exist.");
}