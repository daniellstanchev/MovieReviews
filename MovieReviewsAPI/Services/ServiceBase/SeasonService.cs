using Data.Repositories.IRepositories;
using DTOs;
using Entities;
using Services.IServices;

namespace Services.ServiceBase
{
    public class SeasonService : ISeasonService
    {
        private readonly ISeasonRepository _seasonRepository;
        private readonly IEpisodeRepository _episodeRepository;

        public SeasonService(ISeasonRepository seasonRepository, IEpisodeRepository episodeRepository)
        {
            _seasonRepository = seasonRepository;
            _episodeRepository = episodeRepository;
        }

        public async Task<IEnumerable<Season>> GetAllSeasonsAsync()
        {
            return await _seasonRepository.GetAllAsync();
        }

        public async Task<Season?> GetSeasonDetailsAsync(int id)
        {
            return await _seasonRepository.GetSeasonWithEpisodesAsync(id);
        }

        public async Task AddSeasonAsync(Season season)
        {
            await _seasonRepository.AddAsync(season);
            await _seasonRepository.SaveChangesAsync();
        }

        public async Task UpdateSeasonAsync(Season season)
        {
            _seasonRepository.Update(season);
            await _seasonRepository.SaveChangesAsync();
        }

        public async Task DeleteSeasonAsync(int id)
        {
            var season = await _seasonRepository.GetByIdAsync(id);
            if (season != null)
            {
                _seasonRepository.Remove(season);
                await _seasonRepository.SaveChangesAsync();
            }
        }

        public async Task AddEpisodeToSeasonAsync(int seasonId, CreateEpisodeDto dto)
        {
            var season = await _seasonRepository.GetByIdAsync(seasonId);

            if (season == null)
            {
                throw new ArgumentException($"Season with ID {seasonId} not found.");
            }

            var episode = new Episode
            {
                Title = dto.Title,
                Description = dto.Description,
                Number = dto.EpisodeNumber,
                SeasonId = seasonId
            };

            await _episodeRepository.AddAsync(episode);

            season.Episodes.Add(episode);
            _seasonRepository.Update(season);

            await _seasonRepository.SaveChangesAsync();
            await _episodeRepository.SaveChangesAsync();
        }

        public async Task<Season?> GetByIdAsync(int id)
        {
            return await _seasonRepository.GetByIdAsync(id);
        }
    }
}
