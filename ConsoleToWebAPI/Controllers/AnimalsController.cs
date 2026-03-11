using Microsoft.AspNetCore.Mvc;
using ConsoleToWebAPI.Models;

namespace ConsoleToWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnimalsController : ControllerBase
    {
        private static List<AnimalModel> animals = new List<AnimalModel>
        {
            new AnimalModel { Id = 1, Name = "Leo", Species = "Lion", Age = 5 },
            new AnimalModel { Id = 2, Name = "Milo", Species = "Cat", Age = 2 }
        };

        [HttpGet]
        public IActionResult GetAnimals() => Ok(animals);

        [HttpGet("{id}")]
        public IActionResult GetAnimal(int id)
        {
            var animal = animals.FirstOrDefault(a => a.Id == id);
            if (animal == null) return NotFound();
            return Ok(animal);
        }

        [HttpPost]
        public IActionResult AddAnimal(AnimalModel animal)
        {
            animal.Id = animals.Max(a => a.Id) + 1;
            animals.Add(animal);
            return CreatedAtAction(nameof(GetAnimal), new { id = animal.Id }, animal);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateAnimal(int id, AnimalModel animal)
        {
            var existing = animals.FirstOrDefault(a => a.Id == id);
            if (existing == null) return NotFound();

            existing.Name = animal.Name;
            existing.Species = animal.Species;
            existing.Age = animal.Age;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAnimal(int id)
        {
            var animal = animals.FirstOrDefault(a => a.Id == id);
            if (animal == null) return NotFound();

            animals.Remove(animal);
            return NoContent();
        }
    }
}