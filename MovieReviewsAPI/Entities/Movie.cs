using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Movie
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Title { get; set; } = null!;

        [MaxLength(1000)]
        public string? Description { get; set; }
        [Required]
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public List<Review> Reviews { get; set; } = new();
        public List<MovieActor> MovieActors { get; set; } = new();
        public List<MovieGenre> MovieGenres { get; set; } = new();
    }
}
