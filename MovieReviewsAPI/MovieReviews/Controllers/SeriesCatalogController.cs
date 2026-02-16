using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Services.IServices;
using Entities;
using DTOs;

namespace MovieReviews.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeriesCatalogController : ControllerBase
    {
        private readonly ISeriesService _seriesService;
        private readonly IAccountService _accountService;
        private readonly IGenreService _genreService;
        private readonly ISeasonService _seasonService;

        public SeriesCatalogController(
            ISeriesService seriesService,
            IAccountService accountService,
            IGenreService genreService,
            ISeasonService seasonService)
        {
            _seriesService = seriesService;
            _accountService = accountService;
            _genreService = genreService;
            _seasonService = seasonService;
        }

        [AllowAnonymous]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllSeries()
        {
            var series = await _seriesService.GetAllSeriesAsync();
            return Ok(series.Select(s => new {
                s.Id,
                s.Title,
                s.Description,
                s.ReleaseYear,
                AvgRating = s.Seasons.Any()
                    ? s.Seasons.Average(se => se.Reviews.Any()
                        ? se.Reviews.Average(r => r.Score)
                        : 0)
                    : 0,
                Genres = s.SeriesGenres.Select(g => g.Genre.Name),
                Actors = s.SeriesActors.Select(a => a.Actor.Name)
            }));
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSeriesDetails(int id)
        {
            var series = await _seriesService.GetSeriesDetailsAsync(id);

            if (series == null)
                return BadRequest($"No Series were found with id {id}!");

            return Ok(new
            {
                series.Id,
                series.Title,
                series.Description,
                series.ReleaseYear,
                Genres = series.SeriesGenres.Select(g => g.Genre.Name),
                Actors = series.SeriesActors.Select(a => new { a.Actor.Name, a.Actor.Birthday }),
                Seasons = series.Seasons.Select(se => new {
                    se.Id,
                    se.Number,
                    AvgRating = se.Reviews.Any() ? se.Reviews.Average(r => r.Score) : 0,
                    Episodes = se.Episodes.Select(e => new {
                        e.Id,
                        e.Number,
                        e.Title,
                        e.Description
                    })
                })
            });
        }

        [HttpPost("add-series")]
        [Authorize]
        public async Task<IActionResult> AddSeries([FromBody] CreateSeriesDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var series = await _seriesService.AddSeriesAsync(dto);
            return Ok("Series added successfully!");
        }

        
        [HttpPost("{seriesId}/add-season")]
        [Authorize]
        public async Task<IActionResult> AddSeason(int seriesId, [FromBody] CreateSeasonDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var season = await _seriesService.AddSeasonWithEpisodesAsync(seriesId, dto);
            return Ok("Season is added successfully!");
        }
        
        [HttpPost("season/{seasonId}/add-episode")]
        [Authorize]
        public async Task<IActionResult> AddEpisode(int seasonId, [FromBody] CreateEpisodeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _seasonService.AddEpisodeToSeasonAsync(seasonId, dto);
            return Ok("Episode added to season successfully!");
        }
        


        [AllowAnonymous]
        [HttpGet("search-by-title")]
        public async Task<IActionResult> SearchByTitle([FromQuery] string title)
        {
            var series = await _seriesService.GetAllSeriesAsync();

            if (series == null)
                return BadRequest($"No series were found with title {title}!");

            var result = series.Where(s => s.Title.ToLower().Contains(title.ToLower()))
                .Select(s => new {
                    s.Id,
                    s.Title,
                    s.Description,
                    Genres = s.SeriesGenres.Select(g => g.Genre.Name),
                    Actors = s.SeriesActors.Select(a => a.Actor.Name)
                });

            return result.Any() ? Ok(result) : BadRequest($"No series were found with {title}!");
        }
        

        [AllowAnonymous]
        [HttpGet("by-genre/{genreId}")]
        public async Task<IActionResult> GetByGenre(int genreId)
        {
            var series = await _seriesService.GetAllSeriesAsync();
            Genre? Genre = await _genreService.GetByIdAsync(genreId);

            if (Genre == null)
                return BadRequest($"No genre was found with id {genreId}!");

            var result = series
                .Where(s => s.SeriesGenres.Any(g => g.GenreId == genreId))
                .Select(s => new {
                    s.Id,
                    s.Title,
                    Genres = s.SeriesGenres.Select(g => g.Genre.Name),
                    Actors = s.SeriesActors.Select(a => a.Actor.Name)
                });

            return result.Any() ? Ok(result) : BadRequest($"No series were found with genre {Genre.Name}!");
        }

        [Authorize]
        [HttpGet("suggested")]
        public async Task<IActionResult> GetSuggestedSeries()
        {
            var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var suggested = await _accountService.GetSuggestedSeriesAsync(accountId);

            if (!suggested.Any())
                return BadRequest("No suggestions were found for you!");

            return Ok(suggested.Select(s => new {
                s.Id,
                s.Title,
                Genres = s.SeriesGenres.Select(g => g.Genre.Name),
                Actors = s.SeriesActors.Select(a => a.Actor.Name),
                AvgRating = s.Seasons.Any()
                    ? s.Seasons.Average(se => se.Reviews.Any()
                        ? se.Reviews.Average(r => r.Score)
                        : 0)
                    : 0
            }));
        }
    }
}
