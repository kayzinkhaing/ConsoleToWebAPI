using Microsoft.AspNetCore.Mvc;

namespace ConsoleTokenAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("This is a test API!");

        [HttpGet("{name}")]
        public IActionResult Greet(string name) => Ok($"Hello, {name}!");

        [HttpPost("echo")]
        public IActionResult Echo([FromBody] object data) => Ok(data);
    }
}