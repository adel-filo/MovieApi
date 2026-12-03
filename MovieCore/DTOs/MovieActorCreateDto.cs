using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieActorCreateDto
    {
        [Required]
        public int ActorId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Role { get; set; } = string.Empty;
    }
}