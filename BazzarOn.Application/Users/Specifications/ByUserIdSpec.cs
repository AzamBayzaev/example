using Ardalis.Specification;

namespace BazzarOn.Application.Users.Specifications;

public class ByUserIdSpec : Specification<Domain.Entities.User>
{
    public ByUserIdSpec(Guid userId, bool asnotracking = false)
    {
        if (asnotracking)
            Query.AsNoTracking();

        Query.Where(x => x.Id == userId);
    }
}