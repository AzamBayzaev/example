using BazzarOn.Application.Users.Models;
using BazzarOn.Application.Users.Repositories;
using BazzarOn.Application.Users.Specifications;
using BazzarOn.Mediator.Helper.Common.Models;
using BazzarOn.Mediator.Helper.Queries;

namespace BazzarOn.Application.Users.Queries;

public sealed record GetAllUserQuery(
    string? Username,
    string? UserRole,
    PaginationInfo PaginationInfo
) : IQuery<PaginatedResult<UserDto>>;

internal sealed class GetAllUserQueryHandler : IQueryHandler<GetAllUserQuery, PaginatedResult<UserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly UserMapper _userMapper;

    public GetAllUserQueryHandler(
        IUserRepository userRepository,
        UserMapper userMapper)
    {
        _userRepository = userRepository;
        _userMapper = userMapper;
    }

    public async Task<PaginatedResult<UserDto>> Handle(GetAllUserQuery query, CancellationToken cancellationToken)
    {
        var spec = new FilterUserSpec(
            query.Username,
            query.UserRole,
            query.PaginationInfo.Index,
            query.PaginationInfo.Size
        );

        var users = await _userRepository.ListAsync(spec, cancellationToken);
        var totalCount = await _userRepository.CountAsync(spec, cancellationToken);

        var userDtos = _userMapper.Map(users);

        return new PaginatedResult<UserDto>(userDtos, totalCount);
    }
}