using Microsoft.AspNetCore.Mvc;
using Day19Api.Models;
using Day19Api.Services;
namespace Day19Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _service;
        public StudentController(StudentService service)
        {
            _service = service;
        }
        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(_service.GetAll());
        }
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            return Ok(_service.Add(student));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var result = _service.Delete(id);
            if (!result)
                return NotFound();
            return Ok();
        }
    }
}