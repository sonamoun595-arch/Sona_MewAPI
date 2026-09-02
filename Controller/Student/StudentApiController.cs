using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sona_NewAPI.Data;

namespace Sona_NewAPI.Controllers
{
    [Route("api/[controller]")] // Endpoint: api/StudentApi
    [ApiController]               // បញ្ជាក់ថាជា Web API Controller
    public class StudentApiController : ControllerBase
    {
        private readonly SchoolDbContext _context;

        public StudentApiController(SchoolDbContext context) { _context = context; }

        [HttpGet] // HTTP GET Request
        public async Task<IActionResult> GetStudents()
        {
            // ប្រើប្រាស់ await ជាមួយ ToListAsync() ដើម្បីទាញយកទិន្នន័យដោយមិនបិទជិត (Non-Blocking Thread)
            var students = await _context.Students.ToListAsync();

            if (students == null || students.Count == 0)
                return NotFound("រកមិនឃើញទិន្នន័យសិស្សឡើយ!");

            return Ok(students); // Status Code 200 + JSON Data
        }
    }
}