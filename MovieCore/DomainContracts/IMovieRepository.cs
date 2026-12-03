using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllAsync(string? genre = null, int? year = null, string? actor = null);
        Task<IEnumerable<Movie>> GetAllWithDetailsAsync();
        Task<Movie?> GetAsync(int id, bool includeDetails = false);
        Task<bool> AnyAsync(int id);
        Task<bool> MovieActorExistsAsync(int movieId, int actorId);
        void Add(Movie movie);
        void AddMovieActor(MovieActor movieActor);
        void Update(Movie movie);
        void Remove(Movie movie);
    }
}