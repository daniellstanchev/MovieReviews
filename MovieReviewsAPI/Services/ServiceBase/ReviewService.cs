using Data.Repositories.IRepositories;
using DTOs;
using Entities;
using Services.IServices;

namespace Services.ServiceBase
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<IEnumerable<Review>> GetAllAsync() => await _reviewRepository.GetAllAsync();

        public async Task<Review?> GetByIdAsync(int id) => await _reviewRepository.GetByIdAsync(id);

        public async Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId) =>
            await _reviewRepository.GetReviewsForMovieAsync(movieId);

        public async Task<Review> CreateAsync(Review review)
        {
            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();
            return review;
        }

        public async Task UpdateAsync(Review review)
        {
            _reviewRepository.Update(review);
            await _reviewRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review != null)
            {
                _reviewRepository.Remove(review);
                await _reviewRepository.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<Review>> GetReviewsForMovieAsync(int movieId)
        {
            return await _reviewRepository.GetReviewsForMovieAsync(movieId);
        }
        public async Task<SeriesReviewSummaryDto> GetReviewsForSeriesAsync(int seriesId)
        {
            return await _reviewRepository.GetReviewsForSeriesAsync(seriesId);
        }
        public async Task<List<object>> GetTopDiscussedAsync()
        {
            return await _reviewRepository.GetTopDiscussedAsync();
        }
        public async Task<List<object>> GetTopRatedAsync()
        {
            return await _reviewRepository.GetTopRatedAsync();
        }

        public async Task<MessageResponse> DeleteReviewAsync(int id)
        {
            Review? review = await _reviewRepository.GetByIdAsync(id);

            if (review == null)
                return new MessageResponse
                {
                    Success = false,
                    Message = $"There is no review with id {id}!"
                };

            _reviewRepository.Remove(review);
            await _reviewRepository.SaveChangesAsync();
            return new MessageResponse
            {
                Success = true,
                Message = $"Review with id {id} was deleted successfully!"
            };
        }
    }
}
