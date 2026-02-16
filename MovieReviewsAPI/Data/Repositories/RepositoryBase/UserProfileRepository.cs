using Data.Repositories.IRepositories;
using Entities;

namespace Data.Repositories.RepositoryBase
{
    public class UserProfileRepository : Repository<UserProfile>, IUserProfileRepository
    {
        public UserProfileRepository(AppDbContext context) : base(context) { }
    }
}
