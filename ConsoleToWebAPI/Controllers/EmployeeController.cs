using Microsoft.AspNetCore.Mvc;
using ConsoleToWebAPI.Models;

namespace ConsoleToWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static List<EmployeeModel> employees = new List<EmployeeModel>
        {
            new EmployeeModel { Id = 1, Name = "Alice", Position = "Developer", Salary = 5000 },
            new EmployeeModel { Id = 2, Name = "Bob", Position = "Manager", Salary = 7000 }
        };

        [HttpGet]
        public IActionResult GetEmployees() => Ok(employees);

        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost]
        public IActionResult AddEmployee(EmployeeModel emp)
        {
            emp.Id = employees.Max(e => e.Id) + 1;
            employees.Add(emp);
            return CreatedAtAction(nameof(GetEmployee), new { id = emp.Id }, emp);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, EmployeeModel emp)
        {
            var existing = employees.FirstOrDefault(e => e.Id == id);
            if (existing == null) return NotFound();

            existing.Name = emp.Name;
            existing.Position = emp.Position;
            existing.Salary = emp.Salary;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            employees.Remove(emp);
            return NoContent();
        }
    }
}