using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class UserProfileDTO
    {
        [Required(ErrorMessage = "Please enter your first name!"),
            MaxLength(25, ErrorMessage = "First name is too long!")]
        public string FirstName { get; set; } = null!;
        [Required(ErrorMessage = "Please enter your last name!"),
            MaxLength(25, ErrorMessage = "Last name is too long!")]
        public string LastName { get; set; } = null!;
        public DateOnly? Birthday { get; set; }
        [MaxLength(200, ErrorMessage = "Bio is too long!")]
        public string? Bio { get; set; }
    }
}
