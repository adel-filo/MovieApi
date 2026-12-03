using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieData.Data;
using MovieCore.Models;
using MovieCore.DTOs;

namespace MovieApi.Controllers
{
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly MovieContext _context;

        public ReviewsController(MovieContext context)
        {
            _context = context;
        }

        [HttpGet("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsForMovie(int movieId)
        {
            var movieExists = await _context.Movies.AnyAsync(m => m.Id == movieId);
            if (!movieExists)
            {
                return NotFound($"Movie with ID {movieId} not found.");
            }

            var reviews = await _context.Reviews
                .AsNoTracking()
                .Where(r => r.MovieId == movieId)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                })
                .ToListAsync();

            return Ok(reviews);
        }

        [HttpPost("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<ReviewDto>> PostReviewForMovie(int movieId, ReviewCreateDto dto)
        {
            var movieExists = await _context.Movies.AnyAsync(m => m.Id == movieId);
            if (!movieExists)
            {
                return NotFound($"Movie with ID {movieId} not found.");
            }

            var review = new Review
            {
                ReviewerName = dto.ReviewerName,
                Comment = dto.Comment,
                Rating = dto.Rating,
                MovieId = movieId
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            var resultDto = new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating
            };

            return CreatedAtAction(nameof(GetReviewsForMovie), new { movieId }, resultDto);
        }

        [HttpDelete("/api/reviews/{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}