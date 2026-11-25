using Ardalis.Specification.EntityFrameworkCore;
using BazzarOn.Domain.Entities;
using BazzarOn.Application.Users.Repositories;

namespace BazzarOn.Infrastructure.Persistence.Repositories;

public  class  UserRepository : RepositoryBase<User>, IUserRepository 
{
   public UserRepository(BazzarOnDbContext onDb) : base(onDb) {}
}