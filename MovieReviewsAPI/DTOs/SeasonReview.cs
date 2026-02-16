namespace DTOs
{
    public class SeasonReview
    {
        public int SeasonNumber { get; set; }
        public int Score { get; set; }
        public string? Content { get; set; }
        public string AccountName { get; set; } = string.Empty;
    }
}
