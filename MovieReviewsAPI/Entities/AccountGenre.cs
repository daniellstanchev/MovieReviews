namespace Entities
{
    public class AccountGenre
    {
        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
    }
}
