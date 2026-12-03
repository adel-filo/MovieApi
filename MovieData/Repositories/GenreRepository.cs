using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Models;
using MovieData.Data;

namespace MovieData.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MovieContext _context;

        public GenreRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> GetAllWithMoviesAsync()
        {
            return await _context.Genres
                .AsNoTracking()
                .Include(g => g.MovieGenres)
                    .ThenInclude(mg => mg.Movie)
                        .ThenInclude(m => m.Reviews)
                .ToListAsync();
        }

        public async Task<Genre?> GetAsync(int id)
        {
            return await _context.Genres.FindAsync(id);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _context.Genres.AnyAsync(g => g.Id == id);
        }
    }
}