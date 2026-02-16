using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Series
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Title { get; set; } = null!;
        [Required, MaxLength(200)]
        public string Description { get; set; } = null!;
        [Required]
        public int ReleaseYear { get; set; }

        public ICollection<Season> Seasons { get; set; } = new List<Season>();
        public ICollection<SeriesGenre> SeriesGenres { get; set; } = new List<SeriesGenre>();
        public ICollection<SeriesActor> SeriesActors { get; set; } = new List<SeriesActor>();
    }
}
