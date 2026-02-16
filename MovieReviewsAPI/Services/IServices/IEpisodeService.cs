using Entities;

namespace Services.IServices
{
    public interface IEpisodeService
    {
        Task<IEnumerable<Episode>> GetAllEpisodesAsync();
        Task<Episode?> GetEpisodeByIdAsync(int id);
        Task AddEpisodeAsync(Episode episode);
        Task UpdateEpisodeAsync(Episode episode);
        Task DeleteEpisodeAsync(int id);
    }
}
