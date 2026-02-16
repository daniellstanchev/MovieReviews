using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Season
    {
        public int Id { get; set; }
        [Required]
        public int Number { get; set; }
        public int SeriesId { get; set; }
        public Series Series { get; set; } = null!;

        public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
