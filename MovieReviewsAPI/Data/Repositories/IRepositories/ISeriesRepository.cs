using Entities;

namespace Data.Repositories.IRepositories
{
    public interface ISeriesRepository : IRepository<Series>
    {
        Task<Series?> GetSeriesWithDetailsAsync(int id);
        Task<List<Series>> GetSeriesByGenresAsync(List<int> genreIds);
    }
}
