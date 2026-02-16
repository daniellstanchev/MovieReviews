using Data.Repositories.IRepositories;
using Entities;

namespace Data.Repositories.RepositoryBase
{
    public class EpisodeRepository : Repository<Episode>, IEpisodeRepository
    {
        public EpisodeRepository(AppDbContext context) : base(context) { }
    }
}
