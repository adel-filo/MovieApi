using MovieCore.DomainContracts;
using MovieData.Data;

namespace MovieData.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MovieContext _context;
        private IMovieRepository? _movies;
        private IReviewRepository? _reviews;
        private IActorRepository? _actors;
        private IGenreRepository? _genres;
        private ICountryRepository? _countries;

        public UnitOfWork(MovieContext context)
        {
            _context = context;
        }

        public IMovieRepository Movies => _movies ??= new MovieRepository(_context);
        public IReviewRepository Reviews => _reviews ??= new ReviewRepository(_context);
        public IActorRepository Actors => _actors ??= new ActorRepository(_context);
        public IGenreRepository Genres => _genres ??= new GenreRepository(_context);
        public ICountryRepository Countries => _countries ??= new CountryRepository(_context);

        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
