using Entities;

namespace Data.Repositories.IRepositories
{
    public interface IGenreRepository : IRepository<Genre>
    {
        Task<Genre?> GetGenreWithMoviesAsync(int id);
        Task<List<Genre>> GetByIdsAsync(List<int> ids);
        Task<List<Genre>> GetByNamesAsync(List<string> names);
        Task<Genre?> GetByNameAsync(string name);
    }
}
