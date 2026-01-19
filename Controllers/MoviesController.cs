using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Testt.Dtos;
using Testt.Models;

namespace Testt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MoviesController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> GetAllAsync([FromForm]MovieDto dto)
        {
            
            using var datastream = new MemoryStream();
            await dto.poster.CopyToAsync(datastream);
            using var datastreamm = new MemoryStream();
            await dto.Photo.CopyToAsync(datastreamm);
            var movie = new Movie
            {
                Title = dto.Title,
                Year = dto.Year,
                Rate = dto.Rate,
                Storeline = dto.Storeline,
                Poster = datastream.ToArray(),
                Photo=datastreamm.ToArray(),
                GenreId = dto.GenreId
            };
            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();
            return Ok(movie);
        }
        

    }
}
