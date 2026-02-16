using DTOs;
using Entities;

namespace Services.IServices
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<Review?> GetByIdAsync(int id);
        Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId);
        Task<Review> CreateAsync(Review review);
        Task UpdateAsync(Review review);
        Task DeleteAsync(int id);
        Task<IEnumerable<Review>> GetReviewsForMovieAsync(int movieId);
        Task<SeriesReviewSummaryDto> GetReviewsForSeriesAsync(int seriesId);
        Task<List<object>> GetTopDiscussedAsync();
        Task<List<object>> GetTopRatedAsync();
        Task<MessageResponse> DeleteReviewAsync(int id);
    }
}
