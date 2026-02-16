using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class CreateSeriesDto
    {
        [Required(ErrorMessage = "Please enter the title of the series!"),
            MaxLength(100, ErrorMessage = "Series title is too long!")]
        public string Title { get; set; } = null!;
        [Required(ErrorMessage = "Please enter the description of the series!"),
            MaxLength(200, ErrorMessage = "Series description is too long!")]
        public string Description { get; set; } = null!;
        [Required(ErrorMessage = "Please enter the release year!")]
        public int ReleaseYear { get; set; }
        public List<string> GenreNames { get; set; } = null!;
        public List<ActorDTO> Actors { get; set; } = null!;
    }

}
