using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Services.IServices;
using DTOs;
using Entities;

namespace MovieReviews.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly ISeriesService _seriesService;
        private readonly ISeasonService _seasonService;
        private readonly IMovieService _movieService;

        public ReviewsController(IReviewService reviewService,
            ISeasonService seasonService, IMovieService movieService,
            ISeriesService seriesService)
        {
            _reviewService = reviewService;
            _seasonService = seasonService;
            _movieService = movieService;
            _seriesService = seriesService;
        }
        [AllowAnonymous]
        [HttpGet("get-movie-reviews/{movieId}")]
        public async Task<IActionResult> GetMovieReviews(int movieId)
        {
            Movie? movie = await _movieService.GetByIdAsync(movieId);
            if (movie == null)
                return NotFound($"There is no movie with id {movieId}!");

            var reviews = await _reviewService.GetReviewsForMovieAsync(movieId);
            if (!reviews.Any())
                return BadRequest($"Movie {movie.Title} does not have any reviews added!");

            return Ok(reviews.Select(r => new {
                r.Id,
                r.Content,
                r.Score,
                Author = r.Account.Username,
                r.CreatedOn
            }));
        }

        [AllowAnonymous]
        [HttpGet("get-series-reviews/{seriesId}")]
        public async Task<IActionResult> GetSeriesReviews(int seriesId)
        {
            Series? series = await _seriesService.GetByIdAsync(seriesId);
            if (series == null)
                return NotFound($"No series were found with id {seriesId}!");

            var reviews = await _reviewService.GetReviewsForSeriesAsync(seriesId);
            if (!reviews.Reviews.Any())
                return BadRequest($"Series {series.Title} does not have any reviews added!");

            return Ok(reviews);
        }

        [AllowAnonymous]
        [HttpGet("top-discussed")]
        public async Task<IActionResult> GetTopDiscussed()
        {
            var result = await _reviewService.GetTopDiscussedAsync();

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("top-rated")]
        public async Task<IActionResult> GetTopRated()
        {
            var result = await _reviewService.GetTopRatedAsync();

            return Ok(result);
        }

        [Authorize]
        [HttpPost("movie-review/{movieId}")]
        public async Task<IActionResult> AddMovieReview(int movieId, [FromBody] AddReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Movie? movie = await _movieService.GetByIdAsync(movieId);
            if(movie == null)
                return NotFound($"No movie was found with id {movieId}");

            var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            Review review = new Review
            {
                MovieId = movieId,
                AccountId = accountId,
                Content = dto.Content,
                Score = dto.Rating,
                CreatedOn = DateTime.Now
            };
            await _reviewService.CreateAsync(review);
            return Ok(new { Message = "Review added successfully!" });
        }

        [Authorize]
        [HttpPost("series-review/{seasonId}")]
        public async Task<IActionResult> AddSeriesReview(int seasonId, [FromBody] AddReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Season? season = await _seasonService.GetByIdAsync(seasonId);
            if (season == null)
                return NotFound($"No season was found with id {seasonId}!");

            var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            Review review = new Review
            {
                SeasonId = seasonId,
                AccountId = accountId,
                Content = dto.Content,
                Score = dto.Rating,
                CreatedOn = DateTime.Now
            };
            await _reviewService.CreateAsync(review);
            return Ok(new { Message = "Review added successfully!" });
        }
    }
}
