using ConsoleToWebAPI.Models;
using ConsoleToWebAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleToWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductRepository _productRepository1;


        // Use Dependency Injection (better practice)
        public ProductController(IProductRepository productRepository, IProductRepository productRepository1)
        {
            _productRepository = productRepository;
            _productRepository1 = productRepository1;
        }

        // POST: api/product
        [HttpPost]
        public IActionResult AddProduct([FromBody] ProductModel product)
        {
            if (product == null)
                return BadRequest("Product is null");

            var id = _productRepository.AddProduct(product);
            var products = _productRepository1.GetAllProducts();

            return Ok(products);
        }

        // GET: api/product
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _productRepository.GetName();
            return Ok(products);
        }
    }
}