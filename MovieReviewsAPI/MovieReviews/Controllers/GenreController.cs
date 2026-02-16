using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services.IServices;

namespace MovieReviews.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenreController : Controller
    {
        private readonly IGenreService _genreService;

        public GenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        [HttpGet]
        public async Task<ActionResult<List<GenreDto>>> GetAll()
        {
            var genres = await _genreService.GetAllAsync();
            return Ok(genres);
        }
    }
}
