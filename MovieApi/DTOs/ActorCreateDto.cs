using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs
{
    public class ActorCreateDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(1850, 2026)]
        public int BirthYear { get; set; }
    }
}