using Data.Repositories.IRepositories;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.RepositoryBase
{
    public class ActorRepository : Repository<Actor>, IActorRepository
    {
        public ActorRepository(AppDbContext context) : base(context) { }

        public async Task<Actor?> GetActorWithMoviesAsync(int id)
        {
            return await _dbSet
                .Include(a => a.MovieActors).ThenInclude(ma => ma.Movie)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }
        public async Task<Actor?> GetByNameAsync(string name)
        {
            return await _context.Actors
                .FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower());
        }
    }
}
