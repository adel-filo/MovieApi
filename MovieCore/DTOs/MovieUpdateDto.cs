using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieUpdateDto
    {
        [Required]
        [StringLength(150, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Required]
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int Duration { get; set; }

        [StringLength(2000)]
        public string? Synopsis { get; set; }

        [StringLength(50)]
        public string? Language { get; set; }

        [Range(0, int.MaxValue)]
        public int? Budget { get; set; }
    }
}