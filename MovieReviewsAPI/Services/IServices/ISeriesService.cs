using DTOs;
using Entities;

namespace Services.IServices
{
    public interface ISeriesService
    {
        Task<IEnumerable<Series>> GetAllSeriesAsync();
        Task<Series?> GetByIdAsync(int id);
        Task<Series?> GetSeriesDetailsAsync(int id);
        Task<Series> AddSeriesAsync(CreateSeriesDto dto);
        Task<Series> AddSeasonWithEpisodesAsync(int seriesId, CreateSeasonDto dto);
        Task UpdateSeriesAsync(Series series);
        Task<MessageResponse> DeleteSeriesAsync(int id);
    }
}
