using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class AddMovieDto
    {
        [Required(ErrorMessage = "Please enter the movie title!"),
            MaxLength(50, ErrorMessage = "Movie title is too long!")]
        public string Title { get; set; } = null!;
        [MaxLength(1000, ErrorMessage = "Description is too long!")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Please enter the release year of the movie!")]
        public int ReleaseYear { get; set; }

        public List<string> GenreNames { get; set; } = new();
        public List<ActorDTO> Actors { get; set; } = new();
    }
}
