using Microsoft.EntityFrameworkCore;
using Testt.IServices;
using Testt.Models;

namespace Testt.Services
{
    public class GenreService : IGenreService
    {
        private readonly ApplicationDbContext _context;

        public GenreService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Genre>> GetAllAsync()
        {
            var genres = await _context.Genres.ToListAsync();
            return genres;
        }
    }
}
