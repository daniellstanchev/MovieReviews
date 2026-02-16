using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Entities
{
    public class UserProfile
    {
        public int Id { get; set; }
        [Required, MaxLength(25)]
        public string FirstName { get; set; } = null!;
        [Required, MaxLength(25)]
        public string LastName { get; set; } = null!;
        public DateOnly? Birthday { get; set; }
        [MaxLength(200)]
        public string? Bio { get; set; }
        public int AccountId { get; set; }
        [JsonIgnore]
        public Account Account { get; set; } = null!;
    }
}
