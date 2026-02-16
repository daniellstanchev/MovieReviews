using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class ChangeUsernameDto
    {
        [Required(ErrorMessage = "Please enter your new username!"),
            MinLength(4, ErrorMessage = "Username is too short!"),
            MaxLength(25, ErrorMessage = "Username is too long!")]
        public string NewUsername { get; set; } = string.Empty;
    }
}
