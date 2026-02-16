using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Please enter your username!"),
            MinLength(3, ErrorMessage = "Username is too short!"),
            MaxLength(25, ErrorMessage = "Username is too long!")]
        public string Username { get; set; } = null!;
        [Required(ErrorMessage = "Please enter your password!"),
            MinLength(4, ErrorMessage = "Password is too short!")]
        public string Password { get; set; } = null!;
    }
}
