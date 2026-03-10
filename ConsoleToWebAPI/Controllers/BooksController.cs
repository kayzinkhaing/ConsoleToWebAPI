using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleToWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        // Example GET
        [HttpGet("all")]
        public IActionResult GetAllBooks()
        {
            return Ok(new[] { "Book1", "Book2", "Book3" });
        }

        // Example POST
        [HttpPost("create")]
        public IActionResult CreateBook([FromBody] string name)
        {
            // pretend we save the book
            return Ok($"Book '{name}' created successfully!");
        }
    }
}