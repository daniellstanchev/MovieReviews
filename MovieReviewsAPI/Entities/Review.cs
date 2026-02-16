using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Review
    {
        public int Id { get; set; }

        [Required, Range(1, 10)]
        public int Score { get; set; }

        [MaxLength(2000)]
        public string? Content { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? MovieId { get; set; }
        public Movie? Movie { get; set; } = null!;
        public int? SeasonId { get; set; }
        public Season? Season { get; set; } = null!;
        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

    }
}
