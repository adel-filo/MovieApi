using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieData.Data;
using MovieCore.Models;
using MovieCore.DTOs;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly MovieContext _context;

        public MoviesController(MovieContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
            [FromQuery] string? genre,
            [FromQuery] int? year,
            [FromQuery] string? actor)
        {
            IQueryable<Movie> query = _context.Movies.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(genre))
            {
                query = query.Where(m => m.Genre.ToLower() == genre.ToLower());
            }

            if (year.HasValue)
            {
                query = query.Where(m => m.Year == year.Value);
            }

            if (!string.IsNullOrWhiteSpace(actor))
            {
                query = query.Where(m => m.MovieActors.Any(ma => ma.Actor.Name.ToLower().Contains(actor.ToLower())));
            }

            var movies = await query
                .Select(m => new MovieDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Genre = m.Genre,
                    Duration = m.Duration
                })
                .ToListAsync();

            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(int id, [FromQuery] bool withactors = false)
        {
            if (withactors)
            {
                var movieWithActors = await _context.Movies
                    .AsNoTracking()
                    .Where(m => m.Id == id)
                    .Select(m => new
                    {
                        m.Id,
                        m.Title,
                        m.Year,
                        m.Genre,
                        m.Duration,
                        Actors = m.MovieActors.Select(ma => new ActorDto
                        {
                            Id = ma.Actor.Id,
                            Name = ma.Actor.Name,
                            BirthYear = ma.Actor.BirthYear,
                            Role = ma.Role
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (movieWithActors == null)
                {
                    return NotFound();
                }

                return Ok(movieWithActors);
            }

            var movie = await _context.Movies
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MovieDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Genre = m.Genre,
                    Duration = m.Duration
                })
                .FirstOrDefaultAsync();

            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        {
            var movieDetail = await _context.Movies
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MovieDetailDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Genre = m.Genre,
                    Duration = m.Duration,
                    Details = m.Details == null ? null : new MovieDetailsDto
                    {
                        Id = m.Details.Id,
                        Synopsis = m.Details.Synopsis,
                        Language = m.Details.Language,
                        Budget = m.Details.Budget
                    },
                    Reviews = m.Reviews.Select(r => new ReviewDto
                    {
                        Id = r.Id,
                        ReviewerName = r.ReviewerName,
                        Comment = r.Comment,
                        Rating = r.Rating
                    }).ToList(),
                    Actors = m.MovieActors.Select(ma => new ActorDto
                    {
                        Id = ma.Actor.Id,
                        Name = ma.Actor.Name,
                        BirthYear = ma.Actor.BirthYear,
                        Role = ma.Role
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (movieDetail == null)
            {
                return NotFound();
            }

            return Ok(movieDetail);
        }

        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
        {
            var movie = new Movie
            {
                Title = dto.Title,
                Year = dto.Year,
                Genre = dto.Genre,
                Duration = dto.Duration
            };

            if (!string.IsNullOrWhiteSpace(dto.Synopsis) ||
                !string.IsNullOrWhiteSpace(dto.Language) ||
                dto.Budget.HasValue)
            {
                movie.Details = new MovieDetails
                {
                    Synopsis = dto.Synopsis ?? string.Empty,
                    Language = dto.Language ?? string.Empty,
                    Budget = dto.Budget ?? 0
                };
            }

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            var resultDto = new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration
            };

            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, resultDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
        {
            var movie = await _context.Movies
                .Include(m => m.Details)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Genre = dto.Genre;
            movie.Duration = dto.Duration;

            if (!string.IsNullOrWhiteSpace(dto.Synopsis) ||
                !string.IsNullOrWhiteSpace(dto.Language) ||
                dto.Budget.HasValue)
            {
                if (movie.Details == null)
                {
                    movie.Details = new MovieDetails
                    {
                        Synopsis = dto.Synopsis ?? string.Empty,
                        Language = dto.Language ?? string.Empty,
                        Budget = dto.Budget ?? 0
                    };
                }
                else
                {
                    movie.Details.Synopsis = dto.Synopsis ?? movie.Details.Synopsis;
                    movie.Details.Language = dto.Language ?? movie.Details.Language;
                    movie.Details.Budget = dto.Budget ?? movie.Details.Budget;
                }
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}