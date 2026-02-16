using Entities;

namespace Data.Repositories.IRepositories
{
    public interface IMovieRepository : IRepository<Movie>
    {
        Task<Movie?> GetMovieWithDetailsAsync(int id);
        Task<List<Movie>> SearchByTitleAsync(string title);
        Task<List<Movie>> SearchByActorNameAsync(string actorName);
        Task<List<Movie>> GetMoviesByGenresAsync(List<int> genreIds);
    }
}
