using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class GenreDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter the name of a genre!"),
            MaxLength(25, ErrorMessage = "Genre name is too long!")]
        public string Name { get; set; } = null!;
    }
}
