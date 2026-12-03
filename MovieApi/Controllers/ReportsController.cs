using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieData.Data;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly MovieContext _context;

        public ReportsController(MovieContext context)
        {
            _context = context;
        }

        [HttpGet("movies/top5pergenre")]
        public async Task<IActionResult> GetTop5MoviesPerGenre()
        {
            var result = await _context.Genres
                .AsNoTracking()
                .Select(g => new
                {
                    Genre = g.Name,
                    TopMovies = g.MovieGenres
                        .Select(mg => mg.Movie)
                        .OrderByDescending(m => m.Reviews.Average(r => (double?)r.Rating) ?? 0)
                        .Take(5)
                        .Select(m => new
                        {
                            m.Id,
                            m.Title,
                            m.Year,
                            AverageRating = Math.Round(m.Reviews.Average(r => (double?)r.Rating) ?? 0, 2),
                            ReviewCount = m.Reviews.Count
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("movies/average-ratings")]
        public async Task<IActionResult> GetAverageRatingsPerGenre()
        {
            var result = await _context.Genres
                .AsNoTracking()
                .Select(g => new
                {
                    Genre = g.Name,
                    MovieCount = g.MovieGenres.Count,
                    ReviewCount = g.MovieGenres.SelectMany(mg => mg.Movie.Reviews).Count(),
                    AverageRating = Math.Round(
                        g.MovieGenres
                            .SelectMany(mg => mg.Movie.Reviews)
                            .Average(r => (double?)r.Rating) ?? 0,
                        2)
                })
                .OrderByDescending(x => x.AverageRating)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("actors/most-active")]
        public async Task<IActionResult> GetMostActiveActors()
        {
            var result = await _context.Movies
                .AsNoTracking()
                .SelectMany(m => m.MovieActors)
                .GroupBy(ma => new
                {
                    ma.ActorId,
                    ma.Actor.Name,
                    ma.Actor.BirthYear
                })
                .Select(g => new
                {
                    g.Key.ActorId,
                    g.Key.Name,
                    g.Key.BirthYear,
                    MovieCount = g.Count()
                })
                .OrderByDescending(a => a.MovieCount)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("movies/longest-per-country")]
        public async Task<IActionResult> GetLongestMoviePerCountry()
        {
            var result = await _context.Countries
                .AsNoTracking()
                .Select(c => new
                {
                    Country = c.Name,
                    LongestMovie = c.Movies
                        .OrderByDescending(m => m.Duration)
                        .Select(m => new
                        {
                            m.Id,
                            m.Title,
                            m.Year,
                            m.Duration
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("movies/with-most-reviews")]
        public async Task<IActionResult> GetMovieWithMostReviews()
        {
            var movie = await _context.Movies
                .AsNoTracking()
                .OrderByDescending(m => m.Reviews.Count)
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    m.Year,
                    ReviewCount = m.Reviews.Count,
                    AverageRating = Math.Round(m.Reviews.Average(r => (double?)r.Rating) ?? 0, 2)
                })
                .FirstOrDefaultAsync();

            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }

        [HttpGet("genres/popular")]
        public async Task<IActionResult> GetPopularGenres()
        {
            var result = await _context.Genres
                .AsNoTracking()
                .Select(g => new
                {
                    GenreId = g.Id,
                    Genre = g.Name,
                    MovieCount = g.MovieGenres.Count
                })
                .OrderByDescending(g => g.MovieCount)
                .ToListAsync();

            return Ok(result);
        }
    }
}