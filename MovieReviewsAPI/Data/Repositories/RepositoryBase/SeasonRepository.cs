using Data.Repositories.IRepositories;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.RepositoryBase
{
    public class SeasonRepository : Repository<Season>, ISeasonRepository
    {
        public SeasonRepository(AppDbContext context) : base(context) { }

        public async Task<Season?> GetSeasonWithEpisodesAsync(int id)
        {
            return await _context.Seasons
                .Include(se => se.Episodes)
                .FirstOrDefaultAsync(se => se.Id == id);
        }
    }
}
