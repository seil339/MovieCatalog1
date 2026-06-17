namespace MovieCatalog.Models
{
    public class Director
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public DateTime? BirthDate { get; set; }
        public string? Country { get; set; }
        public string? Bio { get; set; }
        public string? PhotoPath { get; set; }

        public List<Movie>? Movies { get; set; }
    }
}