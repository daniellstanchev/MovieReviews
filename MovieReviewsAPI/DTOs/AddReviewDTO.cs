using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class AddReviewDto
    {
        [MaxLength(2000, ErrorMessage = "Review is too long!")]
        public string Content { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please enter movie rating!"),
            Range(1, 10, ErrorMessage = "Rating out of range 1-10!")]
        public int Rating { get; set; }
    }
}
