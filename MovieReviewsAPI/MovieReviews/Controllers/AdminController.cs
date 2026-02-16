using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.IServices;

namespace MovieReviews.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] 
    public class AdminController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly IMovieService _movieService;
        private readonly IReviewService _reviewService;
        private readonly ISeriesService _seriesService;

        public AdminController(IAccountService accountService, IMovieService movieService, 
            IReviewService reviewService, ISeriesService seriesService)
        {
            _accountService = accountService;
            _movieService = movieService;
            _reviewService = reviewService;
            _seriesService = seriesService;
        }

        [HttpGet("admin-only")]
        public IActionResult Greetings()
        {
            return Ok("Hi admin!");
        }

        [HttpDelete("delete-account/{id}")]
        public async Task<IActionResult> DeleteAccount(int id)
        {
            var result = await _accountService.DeleteAccountAsync(id);
            if (result.Success) return Ok(result.Message);
            return BadRequest(result.Message);
        }

        [HttpDelete("delete-movie/{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var result = await _movieService.DeleteMovieAsync(id);
            if (result.Success) return Ok(result.Message);
            return BadRequest(result.Message);
        }

        [HttpDelete("delete-series/{id}")]
        public async Task<IActionResult> DeleteSeries(int id)
        {
            var result = await _seriesService.DeleteSeriesAsync(id);
            if (result.Success) return Ok(result.Message);
            else return BadRequest(result.Message);
        }

        [HttpDelete("delete-review/{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var result = await _reviewService.DeleteReviewAsync(id);
            if (result.Success) return Ok(result.Message);
            return BadRequest(result.Message);
        }
    }
}
