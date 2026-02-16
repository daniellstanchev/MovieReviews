using DTOs;
using Entities;

namespace Services.IServices
{
    public interface ISeasonService
    {
        Task<IEnumerable<Season>> GetAllSeasonsAsync();
        Task<Season?> GetSeasonDetailsAsync(int id);
        Task AddSeasonAsync(Season season);
        Task UpdateSeasonAsync(Season season);
        Task DeleteSeasonAsync(int id);
        Task AddEpisodeToSeasonAsync(int seasonId, CreateEpisodeDto dto);
        Task<Season?> GetByIdAsync(int id);
    }
}
