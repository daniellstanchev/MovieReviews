namespace DTOs
{
    public class SeriesReviewSummaryDto
    {
        public int SeriesId { get; set; }
        public double AverageScore { get; set; }
        public List<SeasonReview> Reviews { get; set; } = new();
    }
}
