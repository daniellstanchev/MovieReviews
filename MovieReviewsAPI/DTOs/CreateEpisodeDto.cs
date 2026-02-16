using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class CreateEpisodeDto
    {
        [Required(ErrorMessage = "Please enter the title of the episode!"),
            MaxLength(100, ErrorMessage = "Episode title is too long!")]
        public string Title { get; set; } = null!;
        [MaxLength(200, ErrorMessage = "Episode description is too long!")]
        public string Description { get; set; } = null!;
        [Required(ErrorMessage = "Episode number is required!")]
        public int EpisodeNumber { get; set; }
    }
}
