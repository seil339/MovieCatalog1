namespace MovieCatalog.Models
{
    public class MovieSession
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public DateTime SessionDate { get; set; }
        public string? Hall { get; set; }
        public decimal? Price { get; set; }
        public bool IsPast { get; set; }
        public string? Note { get; set; }

        public Movie? Movie { get; set; }
    }
}