using System.ComponentModel.DataAnnotations;


namespace Entities
{
    public class Account
    {
        public int Id {  get; set; }
        [Required, MaxLength(25)]
        public string Username { get; set; } = null!;
        [Required, MaxLength(500)]
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "User";
        public UserProfile User { get; set; } = null!;
        public List<Review> Reviews { get; set; } = new();
        public List<AccountGenre> AccountGenres { get; set; } = new();
    }
}
