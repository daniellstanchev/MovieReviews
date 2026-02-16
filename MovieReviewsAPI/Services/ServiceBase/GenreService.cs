using Data.Repositories.IRepositories;
using Entities;
using Services.IServices;

namespace Services.ServiceBase
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;

        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public async Task<IEnumerable<Genre>> GetAllAsync() => await _genreRepository.GetAllAsync();

        public async Task<Genre?> GetByIdAsync(int id) => await _genreRepository.GetByIdAsync(id);

        public async Task<Genre?> GetWithMoviesAsync(int id) => await _genreRepository.GetGenreWithMoviesAsync(id);
    }
}
