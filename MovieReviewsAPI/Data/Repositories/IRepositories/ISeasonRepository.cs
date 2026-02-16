using Entities;

namespace Data.Repositories.IRepositories
{
    public interface ISeasonRepository : IRepository<Season>
    {
        Task<Season?> GetSeasonWithEpisodesAsync(int id);
    }
}
