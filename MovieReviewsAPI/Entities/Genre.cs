using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Genre
    {
        public int Id { get; set; }

        [Required, MaxLength(25)]
        public string Name { get; set; } = null!;

        public List<MovieGenre> MovieGenres { get; set; } = new();

        public List<AccountGenre> AccountGenres { get; set; } = new();
    }
}
