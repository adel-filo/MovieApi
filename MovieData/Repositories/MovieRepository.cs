using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Models;
using MovieData.Data;

namespace MovieData.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieContext _context;

        public MovieRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync(string? genre = null, int? year = null, string? actor = null)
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

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetAllWithDetailsAsync()
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(m => m.Reviews)
                .Include(m => m.MovieActors)
                    .ThenInclude(ma => ma.Actor)
                .ToListAsync();
        }

        public async Task<Movie?> GetAsync(int id, bool includeDetails = false)
        {
            if (!includeDetails)
            {
                return await _context.Movies.FindAsync(id);
            }

            return await _context.Movies
                .Include(m => m.Details)
                .Include(m => m.Reviews)
                .Include(m => m.MovieActors)
                    .ThenInclude(ma => ma.Actor)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _context.Movies.AnyAsync(m => m.Id == id);
        }

        public async Task<bool> MovieActorExistsAsync(int movieId, int actorId)
        {
            return await _context.MovieActors.AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == actorId);
        }

        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
        }

        public void AddMovieActor(MovieActor movieActor)
        {
            _context.MovieActors.Add(movieActor);
        }

        public void Update(Movie movie)
        {
            _context.Movies.Update(movie);
        }

        public void Remove(Movie movie)
        {
            _context.Movies.Remove(movie);
        }
    }
}