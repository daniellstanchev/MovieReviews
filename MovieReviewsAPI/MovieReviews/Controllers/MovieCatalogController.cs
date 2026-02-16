using System.Security.Claims;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.IServices;
namespace MovieReviews.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovieCatalogController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IAccountService _accountService;
        private readonly IReviewService _reviewService;
        private readonly IGenreService _genreService;

        public MovieCatalogController(IMovieService movieService, IAccountService accountService,
            IReviewService reviewService, IGenreService genreService)
        {
            _movieService = movieService;
            _accountService = accountService;
            _reviewService = reviewService;
            _genreService = genreService;
        }
        [AllowAnonymous]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _movieService.GetAllAsync();
            return Ok(movies.Select(m => new
            {
                m.Id,
                m.Title,
                m.Description,
                m.ReleaseYear,
                AverageScore = _reviewService.GetReviewsForMovieAsync(m.Id).Result.Any() ?
                    _reviewService.GetReviewsForMovieAsync(m.Id).Result.Average(r => r.Score) : 0,
                Genres = m.MovieGenres.Select(g => g.Genre.Name),
                Actors = m.MovieActors.Select(a => a.Actor.Name)
            }));
        }

        [HttpPost("add-by-name")]
        [Authorize]
        public async Task<IActionResult> AddMovieByName([FromBody] AddMovieDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var movie = await _movieService.AddMovieByNameAsync(dto);

            return Ok(new { message = "Movie added successfully!", movie.Id });
        }
        [AllowAnonymous]
        [HttpGet("by-genre/{genreId}")]
        public async Task<IActionResult> GetByGenre(int genreId)
        {
            var movies = await _movieService.GetMoviesByGenreAsync(new List<int> { genreId });
            Genre? Genre = await _genreService.GetByIdAsync(genreId);

            if (Genre == null)
                return BadRequest($"No genre was found with id {genreId}!");
            if (!movies.Any())
                return BadRequest($"No movies were found with genre {Genre.Name}!");

            return Ok(movies.Select(m => new
            {
                m.Id,
                m.Title,
                Genres = m.MovieGenres.Select(g => g.Genre.Name),
                Actors = m.MovieActors.Select(a => a.Actor.Name)
            }));
        }
        [AllowAnonymous]
        [HttpGet("search-by-title")]
        public async Task<IActionResult> SearchByTitle([FromQuery] string title)
        {
            var movies = await _movieService.SearchByTitleAsync(title);

            if (!movies.Any())
                return BadRequest($"No movies were found with title {title}!");

            return Ok(movies.Select(m => new
            {
                m.Id,
                m.Title,
                Genres = m.MovieGenres.Select(g => g.Genre.Name),
                Actors = m.MovieActors.Select(a => a.Actor.Name)
            }));
        }
        [AllowAnonymous]
        [HttpGet("search-by-actor")]
        public async Task<IActionResult> SearchByActor([FromQuery] string actorName)
        {
            var movies = await _movieService.SearchByActorNameAsync(actorName);

            if (!movies.Any())
                return BadRequest($"No movies were found with actor {actorName}!");

            return Ok(movies.Select(m => new
            {
                m.Id,
                m.Title,
                Genres = m.MovieGenres.Select(g => g.Genre.Name),
                Actors = m.MovieActors.Select(a => a.Actor.Name)
            }));
        }
        [Authorize]
        [HttpGet("suggested")]
        public async Task<IActionResult> GetSuggestedMovies()
        {
            var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var suggestedMovies = await _accountService.GetSuggestedMoviesAsync(accountId);

            if (!suggestedMovies.Any())
                return BadRequest("No suggestions were found for you!");

            return Ok(suggestedMovies.Select(m => new
            {
                m.Id,
                m.Title,
                Genres = m.MovieGenres.Select(g => g.Genre.Name),
                Actors = m.MovieActors.Select(a => a.Actor.Name)
            }));
        }
    }
}
