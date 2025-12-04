using Les7_8.Interfaces;
using Les7_8.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Les7_8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _studentService.GetAllStudents();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Student student)
        {
            _studentService.AddStudent(student);
            return Ok(student);
        }

        [HttpPut]
        public IActionResult Update([FromBody] Student student)
        {
            _studentService.UpdateStudent(student);
            return Ok(student);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _studentService.DeleteStudent(id);
            return Ok();
        }

        [HttpPost("average-grade")]
        public IActionResult CalculateAverageGrade([FromBody] List<int> grades)
        {
            double result = _studentService.CalculateAverageGrade(grades);
            return Ok(result);
        }
    }
}
