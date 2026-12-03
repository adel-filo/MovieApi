namespace MovieCore.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int Duration { get; set; }
        public MovieDetails? Details { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
        public int? DirectorId { get; set; }
        public Director? Director { get; set; }
        public int? CountryId { get; set; }
        public Country? Country { get; set; }
        public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
    }
}