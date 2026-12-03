using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface IGenreRepository
    {
        Task<IEnumerable<Genre>> GetAllWithMoviesAsync();
        Task<Genre?> GetAsync(int id);
        Task<bool> AnyAsync(int id);
    }
}