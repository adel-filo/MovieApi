using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Models;
using MovieData.Data;

namespace MovieData.Repositories
{
    public class CountryRepository : ICountryRepository
    {
        private readonly MovieContext _context;

        public CountryRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Country>> GetAllWithMoviesAsync()
        {
            return await _context.Countries
                .AsNoTracking()
                .Include(c => c.Movies)
                .ToListAsync();
        }
    }
}