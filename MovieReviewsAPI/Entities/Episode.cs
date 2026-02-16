using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Episode
    {
        public int Id { get; set; }
        [Required]
        public int Number { get; set; }
        [Required, MaxLength(100)]
        public string Title { get; set; } = null!;
        [MaxLength(200)]
        public string? Description { get; set; }
        public int SeasonId { get; set; }
        public Season Season { get; set; } = null!;
    }
}
