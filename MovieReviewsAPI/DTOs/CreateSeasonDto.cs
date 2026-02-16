using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class CreateSeasonDto
    {
        [Required(ErrorMessage = "Please enter the season number!")]
        public int SeasonNumber { get; set; }
        public List<CreateEpisodeDto> Episodes { get; set; } = null!;
    }
}
