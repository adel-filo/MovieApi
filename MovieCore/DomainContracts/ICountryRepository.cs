using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface ICountryRepository
    {
        Task<IEnumerable<Country>> GetAllWithMoviesAsync();
    }
}