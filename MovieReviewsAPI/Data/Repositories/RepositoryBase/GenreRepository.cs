using Data.Repositories.IRepositories;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.RepositoryBase
{
    public class GenreRepository : Repository<Genre>, IGenreRepository
    {
        public GenreRepository(AppDbContext context) : base(context) { }

        public async Task<Genre?> GetGenreWithMoviesAsync(int id)
        {
            return await _dbSet
                .Include(g => g.MovieGenres).ThenInclude(mg => mg.Movie)
                .AsNoTracking()
                .ToListAsync()
                .ContinueWith(t => t.Result.FirstOrDefault(g => g.Id == id));
        }
        public async Task<List<Genre>> GetByIdsAsync(List<int> ids)
        {
            return await _context.Genres
                .Where(g => ids.Contains(g.Id))
                .ToListAsync();
        }
        public async Task<List<Genre>> GetByNamesAsync(List<string> names)
        {
            return await _context.Genres
                .Where(g => names.Contains(g.Name))
                .ToListAsync();
        }
        public async Task<Genre?> GetByNameAsync(string name)
        {
            return await _context.Genres
                .FirstOrDefaultAsync(g => g.Name.ToLower() == name.ToLower());
        }
    }
}
