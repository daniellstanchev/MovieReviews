using Data.Repositories.IRepositories;
using Entities;
using Services.IServices;

namespace Services.ServiceBase
{
    public class EpisodeService : IEpisodeService
    {
        private readonly IEpisodeRepository _episodeRepository;

        public EpisodeService(IEpisodeRepository episodeRepository)
        {
            _episodeRepository = episodeRepository;
        }

        public async Task<IEnumerable<Episode>> GetAllEpisodesAsync()
        {
            return await _episodeRepository.GetAllAsync();
        }

        public async Task<Episode?> GetEpisodeByIdAsync(int id)
        {
            return await _episodeRepository.GetByIdAsync(id);
        }

        public async Task AddEpisodeAsync(Episode episode)
        {
            await _episodeRepository.AddAsync(episode);
            await _episodeRepository.SaveChangesAsync();
        }

        public async Task UpdateEpisodeAsync(Episode episode)
        {
            _episodeRepository.Update(episode);
            await _episodeRepository.SaveChangesAsync();
        }

        public async Task DeleteEpisodeAsync(int id)
        {
            var episode = await _episodeRepository.GetByIdAsync(id);
            if (episode != null)
            {
                _episodeRepository.Remove(episode);
                await _episodeRepository.SaveChangesAsync();
            }
        }
    }
}
