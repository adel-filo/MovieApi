using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Models;
using MovieData.Data;

namespace MovieData.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MovieContext _context;

        public ReviewRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Where(r => r.MovieId == movieId)
                .ToListAsync();
        }

        public async Task<Review?> GetAsync(int id)
        {
            return await _context.Reviews.FindAsync(id);
        }

        public void Add(Review review)
        {
            _context.Reviews.Add(review);
        }

        public void Remove(Review review)
        {
            _context.Reviews.Remove(review);
        }
    }
}