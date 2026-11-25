using Ardalis.Specification;

namespace BazzarOn.Application.Users.Specifications;

public class FilterUserSpec : Specification<Domain.Entities.User>
{
    public FilterUserSpec(string? username, string? userRole, int pageNumber, int pageSize)
    {
        if (!string.IsNullOrWhiteSpace(username))
            Query.Where(u => u.Username.Value.Contains(username));

        if (!string.IsNullOrWhiteSpace(userRole))
            Query.Where(u => u.UserRole.ToString() == userRole);

        Query.Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
    }
}