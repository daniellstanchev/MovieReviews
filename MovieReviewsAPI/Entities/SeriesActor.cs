namespace Entities
{
    public class SeriesActor
    {
        public int SeriesId { get; set; }
        public Series Series { get; set; } = null!;
        public int ActorId { get; set; }
        public Actor Actor { get; set; } = null!;
    }
}
