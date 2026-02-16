using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Please enter your old password!"),
            MinLength(4, ErrorMessage = "Password is too short!")]
        public string OldPassword { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please enter your new password!"),
            MinLength(4, ErrorMessage = "Password is too short!")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
