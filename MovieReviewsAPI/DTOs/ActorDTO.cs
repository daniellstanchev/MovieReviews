using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class ActorDTO
    {
        [Required(ErrorMessage = "Please enter the name of the actor!"),
            MaxLength(100, ErrorMessage = "Actor name is too long!")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Please enter the birthday of the actor!")]
        public DateOnly Birthday { get; set; }
    }
}
