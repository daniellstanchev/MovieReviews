using Data.Repositories.IRepositories;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.RepositoryBase
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Review>> GetReviewsForMovieAsync(int movieId)
        {
            return await _dbSet
                .Where(r => r.MovieId == movieId)
                .Include(r => r.Account)
                .ToListAsync();
        }
        public async Task<SeriesReviewSummaryDto> GetReviewsForSeriesAsync(int seriesId)
        {
            var seasons = await _context.Seasons
                .Where(s => s.SeriesId == seriesId)
                .Include(s => s.Reviews)
                .ThenInclude(r => r.Account)
                .ToListAsync();

            if (!seasons.Any())
            {
                throw new Exception("Series does not have any seasons added!");
            }

            var allReviews = seasons
                .SelectMany(s => s.Reviews.Select(r => new SeasonReview
                {
                    SeasonNumber = s.Number,
                    Score = r.Score,
                    Content = r.Content,
                    AccountName = r.Account.Username
                }))
                .ToList();

            double averageScore = allReviews.Any()
                ? allReviews.Average(r => r.Score)
                : 0.0;

            return new SeriesReviewSummaryDto
            {
                SeriesId = seriesId,
                AverageScore = averageScore,
                Reviews = allReviews
            };
        }
        public async Task<List<object>> GetTopDiscussedAsync()
        {
            var movieReviews = await _context.Movies
                .Include(m => m.Reviews)
                .Select(m => new
                {
                    Type = "Movie",
                    Title = m.Title,
                    ReviewsCount = m.Reviews.Count
                })
                .ToListAsync();

            var seriesReviews = await _context.Series
                .Include(s => s.Seasons).ThenInclude(se => se.Reviews)
                .Select(s => new
                {
                    Type = "Series",
                    Title = s.Title,
                    ReviewsCount = s.Seasons.SelectMany(se => se.Reviews).Count()
                })
                .ToListAsync();

            return movieReviews.Concat(seriesReviews)
                .OrderByDescending(x => x.ReviewsCount)
                .Take(5)
                .Cast<object>()
                .ToList();
        }

        public async Task<List<object>> GetTopRatedAsync()
        {
            var movieRatings = await _context.Movies
                .Include(m => m.Reviews)
                .Where(m => m.Reviews.Any())
                .Select(m => new
                {
                    Type = "Movie",
                    Title = m.Title,
                    AvgRating = m.Reviews.Average(r => r.Score)
                })
                .ToListAsync();

            var seriesRatings = await _context.Series
                .Include(s => s.Seasons).ThenInclude(se => se.Reviews)
                .Where(s => s.Seasons.SelectMany(se => se.Reviews).Any())
                .Select(s => new
                {
                    Type = "Series",
                    Title = s.Title,
                    AvgRating = s.Seasons.SelectMany(se => se.Reviews).Average(r => r.Score)
                })
                .ToListAsync();

            return movieRatings.Concat(seriesRatings)
                .OrderByDescending(x => x.AvgRating)
                .Take(5)
                .Cast<object>()
                .ToList();
        }
    }
}
