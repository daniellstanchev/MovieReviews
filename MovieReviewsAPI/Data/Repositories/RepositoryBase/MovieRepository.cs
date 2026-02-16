using Data.Repositories.IRepositories;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.RepositoryBase
{
    public class MovieRepository : Repository<Movie>, IMovieRepository
    {
        public MovieRepository(AppDbContext context) : base(context) { }
        public override async Task<List<Movie>> GetAllAsync()
        {
            return await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Movie?> GetMovieWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(m => m.Reviews)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }
        public async Task<List<Movie>> SearchByTitleAsync(string title)
        {
            return await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .Where(m => m.Title.Contains(title))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Movie>> SearchByActorNameAsync(string actorName)
        {
            return await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .Where(m => m.MovieActors.Any(ma =>
                    (ma.Actor.Name).Contains(actorName)))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Movie>> GetMoviesByGenresAsync(List<int> genreIds)
        {
            return await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .Where(m => m.MovieGenres.Any(mg => genreIds.Contains(mg.GenreId)))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
