using Microsoft.AspNetCore.Mvc;

namespace ConsoleToWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // GET api/values/get-all
        [HttpGet("get-all")]
        public string GetAll()
        {
            return "This is a test API!";
        }

        // GET api/values/get-all-authors
        [HttpGet("get-all-authors")]
        public string GetAllAuthors()
        {
            return "hello , get all authors";
        }

        // GET api/values/books/5
        [HttpGet("books/{id}")]
        public string GetById(int id)
        {
            return "hello " + id;
        }

        // GET api/values/books/5/author/10
        [HttpGet("books/{id}/author/{authorId}")]
        public string GetAuthorById(int id, int authorId)
        {
            return $"hello author address is {id} {authorId}";
        }
        // GET api/values/books/5/author/10
        [HttpGet("search")]
        public string SearchBooks(int id, int authorId,string name , int rating , int price)
        {
            return $"hello from search  {id} {authorId}";
        }
    }
}