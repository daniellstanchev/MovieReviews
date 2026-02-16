using DTOs;
using Entities;

namespace Services.IServices
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task<Movie?> GetDetailsAsync(int id);
        Task<Movie> CreateAsync(Movie movie);
        Task UpdateAsync(Movie movie);
        Task DeleteAsync(int id);
        Task<List<Movie>> SearchByTitleAsync(string title);
        Task<List<Movie>> SearchByActorNameAsync(string actorName);
        Task<List<Movie>> GetMoviesByGenreAsync(List<int> genreIds);
        Task<Movie> AddMovieByNameAsync(AddMovieDto dto);
        Task<MessageResponse> DeleteMovieAsync(int id);
    }
}
