using Data.Repositories.IRepositories;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.RepositoryBase
{
    public class SeriesRepository : Repository<Series>, ISeriesRepository
    {
        public SeriesRepository(AppDbContext context) : base(context) { }

        public override async Task<List<Series>> GetAllAsync()
        {
            return await _context.Series
                .Include(s => s.SeriesGenres).ThenInclude(sg => sg.Genre)
                .Include(s => s.SeriesActors).ThenInclude(sa => sa.Actor)
                .Include(s => s.Seasons).ThenInclude(se => se.Reviews)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Series?> GetSeriesWithDetailsAsync(int id)
        {
            return await _context.Series
                .Include(s => s.Seasons)
                    .ThenInclude(se => se.Episodes)
                .Include(s => s.SeriesActors)
                    .ThenInclude(sa => sa.Actor)
                .Include(s => s.SeriesGenres)
                    .ThenInclude(sg => sg.Genre)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<List<Series>> GetSeriesByGenresAsync(List<int> genreIds)
        {
            return await _context.Series
                .Include(s => s.SeriesGenres).ThenInclude(sg => sg.Genre)
                .Include(s => s.SeriesActors).ThenInclude(sa => sa.Actor)
                .Include(s => s.Seasons).ThenInclude(se => se.Reviews)
                .Where(s => s.SeriesGenres.Any(sg => genreIds.Contains(sg.GenreId)))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
