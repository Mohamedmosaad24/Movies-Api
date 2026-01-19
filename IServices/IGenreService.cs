using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Testt.Models;

namespace Testt.IServices
{
    public interface IGenreService
    {

        Task<List<Genre>>  GetAllAsync();
        
    }
}
