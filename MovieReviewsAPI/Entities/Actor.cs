using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Actor
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;
        [Required]
        public DateOnly Birthday { get; set; }
        public List<MovieActor> MovieActors { get; set; } = new();
        public List<SeriesActor> SeriesActors { get; set; } = new List<SeriesActor>();

    }
}
