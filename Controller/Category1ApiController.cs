using Microsoft.AspNetCore.Mvc;
using Sona_NewAPI.Data;

namespace Sona_NewAPI.Controllers
{
    [Route("api/[controller]")] // URL ដែលត្រូវហៅគឺ: /api/categoryapi
    [ApiController]
    public class Category1ApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Constructor ទទួលយក DbContext តាមរយៈ DI
        public Category1ApiController(AppDbContext context)
        {
            _context = context;
        }

        // Endpoint សម្រាប់ទាញទិន្នន័យទាំងអស់ជាទម្រង់ JSON
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            // .ToList() នឹងបញ្ជាទៅ Database ឱ្យ Select ទិន្នន័យទាំងអស់ពី Table
            var categories = _context.Categories.ToList();
            return Ok(categories);
        }
    }
}