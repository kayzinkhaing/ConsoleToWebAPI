using Microsoft.AspNetCore.Mvc;
using ConsoleToWebAPI.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ConsoleToWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        // In-memory list for demo purposes
        private static readonly List<CountriesModel> Countries = new()
        {
            new CountriesModel { Id = 1, Name = "Myanmar" },
            new CountriesModel { Id = 2, Name = "Thailand" },
            new CountriesModel { Id = 3, Name = "Japan" }
        };

        [HttpGet("details")]
        public IActionResult GetCountryDetails(
        [ModelBinder(BinderType = typeof(CustomBinderCountryDetails))] CountriesModel country)
        {
            return Ok(country);
        }

        // Example using Custom Model Binder
        [HttpGet("filter")]
        public IActionResult GetCountriesByCustomBinder(
            [ModelBinder(BinderType = typeof(CustomBinder))] string[] countries)
        {
            return Ok(countries);
        }

        // GET: api/countries
        [HttpGet]
        public ActionResult<IEnumerable<CountriesModel>> GetAllCountries()
        {
            return Ok(Countries);
        }

        // GET: api/countries/1
        [HttpGet("{id}")]
        public ActionResult<CountriesModel> GetCountryById(int id)
        {
            var country = Countries.FirstOrDefault(c => c.Id == id);
            if (country == null)
                return NotFound($"Country with Id = {id} not found.");

            return Ok(country);
        }

        // POST: api/countries
        [HttpPost]
        public ActionResult<CountriesModel> AddCountry([FromBody] CountriesModel newCountry)
        {
            newCountry.Id = Countries.Any() ? Countries.Max(c => c.Id) + 1 : 1;
            Countries.Add(newCountry);
            return CreatedAtAction(nameof(GetCountryById), new { id = newCountry.Id }, newCountry);
        }

        // PUT: api/countries/1
        [HttpPut("{id}")]
        public ActionResult UpdateCountry(int id, [FromBody] CountriesModel updatedCountry)
        {
            var country = Countries.FirstOrDefault(c => c.Id == id);
            if (country == null)
                return NotFound($"Country with Id = {id} not found.");

            country.Name = updatedCountry.Name;
            return NoContent();
        }

        // DELETE: api/countries/1
        [HttpDelete("{id}")]
        public ActionResult DeleteCountry(int id)
        {
            var country = Countries.FirstOrDefault(c => c.Id == id);
            if (country == null)
                return NotFound($"Country with Id = {id} not found.");

            Countries.Remove(country);
            return NoContent();
        }
    }
}