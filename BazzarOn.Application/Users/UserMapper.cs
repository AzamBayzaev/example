using BazzarOn.Application.Users.Models;
using BazzarOn.Domain.ValueObjects;
using Riok.Mapperly.Abstractions;

namespace BazzarOn.Application.Users;

[Mapper]
public partial class UserMapper
{
    [MapperIgnoreSource(nameof(Domain.Entities.User.IsDeleted))]
    [MapperIgnoreSource(nameof(Domain.Entities.User.UpdatedAt))]
    [MapperIgnoreSource(nameof(Domain.Entities.User.DeletedAt))]
    public partial UserDto Map(Domain.Entities.User user);

    public partial List<UserDto> Map(List<Domain.Entities.User> user);

    private static string MapUsername(Username username) => username.Value;
}