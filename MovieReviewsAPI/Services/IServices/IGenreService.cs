using Entities;

namespace Services.IServices
{
    public interface IGenreService
    {
        Task<IEnumerable<Genre>> GetAllAsync();
        Task<Genre?> GetByIdAsync(int id);
        Task<Genre?> GetWithMoviesAsync(int id);
    }
}
