using DTOs;
using Entities;

namespace Data.Repositories.IRepositories
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<IEnumerable<Review>> GetReviewsForMovieAsync(int movieId);
        Task<SeriesReviewSummaryDto> GetReviewsForSeriesAsync(int seriesId);
        Task<List<object>> GetTopDiscussedAsync();
        Task<List<object>> GetTopRatedAsync();
    }
}
