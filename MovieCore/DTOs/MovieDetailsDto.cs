namespace MovieCore.DTOs
{
    public class MovieDetailsDto
    {
        public int Id { get; set; }
        public string Synopsis { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int Budget { get; set; }
    }
}