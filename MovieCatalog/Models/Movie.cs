namespace MovieCatalog.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? OriginalTitle { get; set; }
        public int Year { get; set; }
        public string? Country { get; set; }
        public string? Genre { get; set; }
        public int? DirectorId { get; set; }
        public string? DirectorName { get; set; }
        public int? Duration { get; set; } // минуты
        public string? Description { get; set; }
        public string? PosterPath { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public double RatingAvg { get; set; }
        public int RatingCount { get; set; }
        public DateTime CreatedAt { get; set; }

        public Director? Director { get; set; }
        public List<Rating>? Ratings { get; set; }
    }
}