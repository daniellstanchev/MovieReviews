using Entities;

namespace Data.Repositories.IRepositories
{
    public interface IActorRepository : IRepository<Actor>
    {
        Task<Actor?> GetActorWithMoviesAsync(int id);
        Task<Actor?> GetByNameAsync(string name);
    }
}
